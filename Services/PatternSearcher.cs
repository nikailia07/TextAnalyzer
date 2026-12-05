using System.Text.RegularExpressions;
using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

public record SearchMatch(int Position, string Value, string Context);

/// <summary>Поиск слов и фраз в документе: обычный (дословный) и по регулярному выражению.</summary>
public class PatternSearcher
{
    private const int ContextSize = 25;

    /// <summary>Поиск слова или фразы без учёта регистра.</summary>
    public IReadOnlyList<SearchMatch> SearchPhrase(DocumentInfo document, string phrase)
    {
        if (string.IsNullOrWhiteSpace(phrase))
        {
            throw new ArgumentException("Поисковый запрос не может быть пустым.");
        }

        return Search(document, Regex.Escape(phrase.Trim()));
    }

    /// <summary>Поиск по шаблону Regex (без учёта регистра). Некорректный шаблон даёт ArgumentException.</summary>
    public IReadOnlyList<SearchMatch> SearchRegex(DocumentInfo document, string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            throw new ArgumentException("Шаблон не может быть пустым.");
        }

        return Search(document, pattern);
    }

    private static IReadOnlyList<SearchMatch> Search(DocumentInfo document, string regexPattern)
    {
        var regex = new Regex(
            regexPattern,
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(2));

        var results = new List<SearchMatch>();
        foreach (Match match in regex.Matches(document.Text))
        {
            if (match.Length == 0)
            {
                continue;
            }

            results.Add(new SearchMatch(
                match.Index,
                match.Value,
                GetContext(document.Text, match.Index, match.Length)));
        }

        return results;
    }

    private static string GetContext(string text, int index, int length)
    {
        int start = Math.Max(0, index - ContextSize);
        int end = Math.Min(text.Length, index + length + ContextSize);

        string snippet = text.Substring(start, end - start)
            .Replace('\r', ' ')
            .Replace('\n', ' ');

        return (start > 0 ? "…" : "") + snippet + (end < text.Length ? "…" : "");
    }
}
