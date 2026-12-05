using System.Text.RegularExpressions;
using TextAnalyzer.Models;
using TextAnalyzer.Services;

namespace TextAnalyzer.UI;

/// <summary>Консольное меню: ввод/вывод, вся логика анализа вынесена в сервисы.</summary>
public class ConsoleMenu
{
    private const int MaxSearchResultsShown = 20;

    private readonly List<DocumentInfo> _documents = new();
    private readonly StopWordsProvider _stopWords = new();
    private readonly PatternSearcher _searcher = new();
    private readonly ResultSaver _saver = new();
    private readonly DocumentComparer _comparer = new();
    private readonly StateStorage _state = new();
    private readonly List<IAnalyzer> _analyzers;

    public ConsoleMenu()
    {
        _analyzers = new List<IAnalyzer>
        {
            new BasicAnalyzer(),
            new WordFrequencyAnalyzer(_stopWords)
        };
    }

    public void Run()
    {
        RestoreSession();

        while (true)
        {
            try
            {
                PrintMenu();
                int choice = ReadInt("Выберите пункт", 0, 8);
                if (choice == 0)
                {
                    Console.WriteLine("До свидания!");
                    return;
                }

                Execute(choice);
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception ex) when (ex is IOException
                                           or UnauthorizedAccessException
                                           or InvalidDataException
                                           or InvalidOperationException
                                           or ArgumentException
                                           or RegexMatchTimeoutException)
            {
                PrintError(ex.Message);
            }
        }
    }

    private void Execute(int choice)
    {
        switch (choice)
        {
            case 1: LoadDocument(); break;
            case 2: ShowDocuments(); break;
            case 3: ShowStats(); break;
            case 4: ShowTopWords(); break;
            case 5: ToggleStopWords(); break;
            case 6: SearchInDocument(); break;
            case 7: CompareDocuments(); break;
            case 8: SaveResults(); break;
        }
    }

    // ---------- Пункты меню ----------

    private void LoadDocument()
    {
        string path = ReadNonEmpty("Путь к текстовому файлу");
        DocumentInfo doc = DocumentLoader.Load(path);

        if (_documents.Any(d => string.Equals(d.FilePath, doc.FilePath, StringComparison.OrdinalIgnoreCase)))
        {
            PrintError("Этот файл уже загружен.");
            return;
        }

        AnalyzeDocument(doc);
        _documents.Add(doc);
        _state.Save(_documents.Select(d => d.FilePath));

        PrintSuccess($"Файл «{doc.FileName}» загружен: слов — {doc.WordCount}, предложений — {doc.SentenceCount}.");
    }

    private void ShowDocuments()
    {
        if (_documents.Count == 0)
        {
            PrintError("Нет загруженных документов. Сначала загрузите файл (пункт 1).");
            return;
        }

        Console.WriteLine("Загруженные документы:");
        for (int i = 0; i < _documents.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_documents[i].FileName}");
        }
    }

    private void ShowStats()
    {
        DocumentInfo? doc = SelectDocument();
        if (doc == null) return;

        Console.WriteLine();
        Console.WriteLine($"Документ: {doc.FileName}");
        Console.WriteLine($"  Символов (с пробелами):   {doc.CharCount}");
        Console.WriteLine($"  Символов (без пробелов):  {doc.CharCountNoSpaces}");
        Console.WriteLine($"  Слов:                     {doc.WordCount}");
        Console.WriteLine($"  Слов без стоп-слов:       {doc.WordsAfterFilter}");
        Console.WriteLine($"  Уникальных слов:          {doc.UniqueWordCount}");
        Console.WriteLine($"  Предложений:              {doc.SentenceCount}");
        Console.WriteLine($"  Слов в предложении (ср.): {doc.AverageWordsPerSentence:F1}");
    }

    private void ShowTopWords()
    {
        DocumentInfo? doc = SelectDocument();
        if (doc == null) return;

        int count = ReadInt($"Сколько слов показать (1-{WordFrequencyAnalyzer.TopN})", 1, WordFrequencyAnalyzer.TopN);
        string mode = _stopWords.Enabled ? "стоп-слова исключены" : "стоп-слова учитываются";

        Console.WriteLine();
        Console.WriteLine($"Самые частые слова в «{doc.FileName}» ({mode}):");
        int rank = 1;
        foreach (WordFrequency item in doc.TopWords.Take(count))
        {
            Console.WriteLine($"  {rank,3}. {item.Word,-25} {item.Count}");
            rank++;
        }
    }

    private void ToggleStopWords()
    {
        _stopWords.Enabled = !_stopWords.Enabled;
        foreach (DocumentInfo doc in _documents)
        {
            AnalyzeDocument(doc);
        }

        PrintSuccess(_stopWords.Enabled
            ? "Стоп-слова исключаются из статистики."
            : "Стоп-слова учитываются в статистике.");
    }

    private void SearchInDocument()
    {
        DocumentInfo? doc = SelectDocument();
        if (doc == null) return;

        Console.WriteLine("Режим поиска: 1 — слово или фраза, 2 — шаблон (регулярное выражение)");
        int mode = ReadInt("Режим", 1, 2);
        string query = ReadNonEmpty(mode == 1 ? "Слово или фраза" : "Шаблон Regex");

        IReadOnlyList<SearchMatch> matches = mode == 1
            ? _searcher.SearchPhrase(doc, query)
            : _searcher.SearchRegex(doc, query);

        if (matches.Count == 0)
        {
            Console.WriteLine("Совпадений не найдено.");
            return;
        }

        Console.WriteLine($"Найдено совпадений: {matches.Count}");
        foreach (SearchMatch match in matches.Take(MaxSearchResultsShown))
        {
            Console.WriteLine($"  [{match.Position}] {match.Context}");
        }

        if (matches.Count > MaxSearchResultsShown)
        {
            Console.WriteLine($"  … и ещё {matches.Count - MaxSearchResultsShown}");
        }
    }

    private void CompareDocuments()
    {
        if (_documents.Count < 2)
        {
            PrintError("Для сравнения нужно загрузить минимум два документа.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine(_comparer.BuildTable(_documents));
    }

    private void SaveResults()
    {
        if (_documents.Count == 0)
        {
            PrintError("Нет данных для сохранения: загрузите хотя бы один документ.");
            return;
        }

        Console.Write("Имя файла (.txt или .json) [analysis_results.txt]: ");
        string input = ReadLine().Trim();
        string path = input.Length == 0 ? "analysis_results.txt" : input;

        _saver.Save(_documents, path);
        PrintSuccess($"Результаты сохранены: {Path.GetFullPath(path.Trim('"'))}");
    }

    // ---------- Вспомогательные методы ----------

    private void RestoreSession()
    {
        if (_stopWords.Count == 0)
        {
            PrintError("Файл stopwords.txt не найден или пуст: стоп-слова исключаться не будут.");
        }

        foreach (string path in _state.Load())
        {
            try
            {
                DocumentInfo doc = DocumentLoader.Load(path);
                AnalyzeDocument(doc);
                _documents.Add(doc);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                PrintError($"Не удалось восстановить «{path}»: {ex.Message}");
            }
        }
    }

    private void AnalyzeDocument(DocumentInfo doc)
    {
        foreach (IAnalyzer analyzer in _analyzers)
        {
            analyzer.Analyze(doc);
        }
    }

    private DocumentInfo? SelectDocument()
    {
        if (_documents.Count == 0)
        {
            PrintError("Нет загруженных документов. Сначала загрузите файл (пункт 1).");
            return null;
        }

        if (_documents.Count == 1)
        {
            return _documents[0];
        }

        ShowDocuments();
        int number = ReadInt("Номер документа", 1, _documents.Count);
        return _documents[number - 1];
    }

    private void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== АНАЛИЗАТОР ТЕКСТОВЫХ ДОКУМЕНТОВ =====");
        Console.WriteLine($"Документов: {_documents.Count} | Стоп-слова: {(_stopWords.Enabled ? "исключаются" : "учитываются")}");
        Console.WriteLine(" 1. Загрузить текстовый файл");
        Console.WriteLine(" 2. Список загруженных документов");
        Console.WriteLine(" 3. Статистика документа (символы, слова, предложения)");
        Console.WriteLine(" 4. Наиболее частые слова");
        Console.WriteLine(" 5. Включить/выключить исключение стоп-слов");
        Console.WriteLine(" 6. Поиск слов и фраз по шаблону");
        Console.WriteLine(" 7. Сравнить документы");
        Console.WriteLine(" 8. Сохранить результаты в файл");
        Console.WriteLine(" 0. Выход");
    }

    private static string ReadLine() => Console.ReadLine() ?? throw new EndOfStreamException();

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = ReadLine().Trim();
            if (value.Length > 0)
            {
                return value;
            }

            PrintError("Значение не может быть пустым.");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(ReadLine().Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            PrintError($"Введите целое число от {min} до {max}.");
        }
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ResetColor();
    }

    private static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
