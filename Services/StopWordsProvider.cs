namespace TextAnalyzer.Services;

/// <summary>Список стоп-слов из файла stopwords.txt (по одному слову в строке, # — комментарий).</summary>
public class StopWordsProvider
{
    private readonly HashSet<string> _words = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Если false, стоп-слова не исключаются из статистики.</summary>
    public bool Enabled { get; set; } = true;

    public int Count => _words.Count;

    public StopWordsProvider(string? filePath = null)
    {
        filePath ??= Path.Combine(AppContext.BaseDirectory, "stopwords.txt");
        LoadFromFile(filePath);
    }

    public bool IsStopWord(string word) => Enabled && _words.Contains(word);

    private void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return;
        }

        foreach (string line in File.ReadLines(filePath))
        {
            string word = line.Trim().ToLowerInvariant();
            if (word.Length > 0 && !word.StartsWith('#'))
            {
                _words.Add(word);
            }
        }
    }
}
