using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Сохранение результатов анализа в файл: .json или текстовый отчёт (.txt и любое другое расширение).</summary>
public class ResultSaver
{
    private readonly DocumentComparer _comparer = new();

    private record DocumentReport(
        string FileName,
        int Characters,
        int CharactersWithoutSpaces,
        int Words,
        int WordsWithoutStopWords,
        int UniqueWords,
        int Sentences,
        List<WordFrequency> TopWords);

    public void Save(IReadOnlyList<DocumentInfo> documents, string path)
    {
        if (documents.Count == 0)
        {
            throw new InvalidOperationException("Нет данных для сохранения: загрузите хотя бы один документ.");
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Имя файла не указано.");
        }

        string fullPath = Path.GetFullPath(path.Trim().Trim('"'));
        string content = Path.GetExtension(fullPath).Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? BuildJson(documents)
            : BuildTextReport(documents);

        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(fullPath, content, new UTF8Encoding(true));
    }

    public string BuildTextReport(IReadOnlyList<DocumentInfo> documents)
    {
        var sb = new StringBuilder();
        sb.AppendLine("РЕЗУЛЬТАТЫ АНАЛИЗА ТЕКСТОВЫХ ДОКУМЕНТОВ");
        sb.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine();

        foreach (var doc in documents)
        {
            sb.AppendLine($"Документ: {doc.FileName}");
            sb.AppendLine($"Путь: {doc.FilePath}");
            sb.AppendLine($"Символов (с пробелами): {doc.CharCount}");
            sb.AppendLine($"Символов (без пробелов): {doc.CharCountNoSpaces}");
            sb.AppendLine($"Слов: {doc.WordCount}");
            sb.AppendLine($"Слов без стоп-слов: {doc.WordsAfterFilter}");
            sb.AppendLine($"Уникальных слов: {doc.UniqueWordCount}");
            sb.AppendLine($"Предложений: {doc.SentenceCount}");
            sb.AppendLine("Наиболее частые слова:");

            int rank = 1;
            foreach (var word in doc.TopWords.Take(10))
            {
                sb.AppendLine($"  {rank,2}. {word.Word} — {word.Count}");
                rank++;
            }

            sb.AppendLine();
        }

        if (documents.Count > 1)
        {
            sb.AppendLine("СРАВНЕНИЕ ДОКУМЕНТОВ");
            sb.AppendLine(_comparer.BuildTable(documents));
        }

        return sb.ToString();
    }

    private static string BuildJson(IReadOnlyList<DocumentInfo> documents)
    {
        var reports = documents.Select(d => new DocumentReport(
            d.FileName,
            d.CharCount,
            d.CharCountNoSpaces,
            d.WordCount,
            d.WordsAfterFilter,
            d.UniqueWordCount,
            d.SentenceCount,
            d.TopWords.ToList()));

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        return JsonSerializer.Serialize(reports, options);
    }
}
