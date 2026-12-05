namespace TextAnalyzer.Models;

/// <summary>Слово и число его вхождений в документе.</summary>
public class WordFrequency
{
    public string Word { get; }
    public int Count { get; }

    public WordFrequency(string word, int count)
    {
        Word = word;
        Count = count;
    }
}

/// <summary>
/// Загруженный текстовый документ и результаты его анализа.
/// Статистику заполняют анализаторы (IAnalyzer) через методы Set..., снаружи свойства только для чтения.
/// </summary>
public class DocumentInfo
{
    private readonly List<WordFrequency> _topWords = new();

    public string FilePath { get; }
    public string FileName => Path.GetFileName(FilePath);
    public string Text { get; }

    public int CharCount { get; private set; }
    public int CharCountNoSpaces { get; private set; }
    public int WordCount { get; private set; }
    public int SentenceCount { get; private set; }

    /// <summary>Количество различных слов (с учётом фильтра стоп-слов).</summary>
    public int UniqueWordCount { get; private set; }

    /// <summary>Количество слов после исключения стоп-слов.</summary>
    public int WordsAfterFilter { get; private set; }

    public IReadOnlyList<WordFrequency> TopWords => _topWords;

    public double AverageWordsPerSentence =>
        SentenceCount == 0 ? 0 : (double)WordCount / SentenceCount;

    public DocumentInfo(string filePath, string text)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public void SetBasicStats(int chars, int charsNoSpaces, int words, int sentences)
    {
        CharCount = chars;
        CharCountNoSpaces = charsNoSpaces;
        WordCount = words;
        SentenceCount = sentences;
    }

    public void SetFrequencyStats(IEnumerable<WordFrequency> topWords, int uniqueWords, int wordsAfterFilter)
    {
        _topWords.Clear();
        _topWords.AddRange(topWords);
        UniqueWordCount = uniqueWords;
        WordsAfterFilter = wordsAfterFilter;
    }
}
