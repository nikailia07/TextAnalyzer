using System.Text.RegularExpressions;
using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Подсчёт символов, слов и предложений.</summary>
public class BasicAnalyzer : IAnalyzer
{
    // Конец предложения: . ! ? … за которыми идёт пробел (так "3.14" не режется на два предложения).
    private static readonly Regex SentenceSplit = new(@"(?<=[.!?…])\s+", RegexOptions.Compiled);

    public string Name => "Базовая статистика";

    public void Analyze(DocumentInfo document)
    {
        string text = document.Text;

        int chars = text.Length;
        int charsNoSpaces = text.Count(c => !char.IsWhiteSpace(c));
        int words = TextTokenizer.GetWords(text).Count();
        int sentences = SentenceSplit
            .Split(text)
            .Count(part => part.Any(char.IsLetterOrDigit));

        document.SetBasicStats(chars, charsNoSpaces, words, sentences);
    }
}
