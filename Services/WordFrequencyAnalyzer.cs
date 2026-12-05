using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Частотный анализ: самые частые слова без стоп-слов.</summary>
public class WordFrequencyAnalyzer : IAnalyzer
{
    public const int TopN = 50;

    private readonly StopWordsProvider _stopWords;

    public string Name => "Частотный анализ слов";

    public WordFrequencyAnalyzer(StopWordsProvider stopWords)
    {
        _stopWords = stopWords ?? throw new ArgumentNullException(nameof(stopWords));
    }

    public void Analyze(DocumentInfo document)
    {
        var frequencies = new Dictionary<string, int>();
        int wordsAfterFilter = 0;

        foreach (string raw in TextTokenizer.GetWords(document.Text))
        {
            string word = raw.ToLowerInvariant();
            if (_stopWords.IsStopWord(word))
            {
                continue;
            }

            wordsAfterFilter++;
            frequencies[word] = frequencies.GetValueOrDefault(word) + 1;
        }

        var top = frequencies
            .OrderByDescending(p => p.Value)
            .ThenBy(p => p.Key, StringComparer.Ordinal)
            .Take(TopN)
            .Select(p => new WordFrequency(p.Key, p.Value));

        document.SetFrequencyStats(top, frequencies.Count, wordsAfterFilter);
    }
}
