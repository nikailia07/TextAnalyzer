using System.Text.RegularExpressions;

namespace TextAnalyzer.Services;

/// <summary>Разбиение текста на слова. Слово: буквы/цифры, допускаются дефис и апостроф внутри.</summary>
public static class TextTokenizer
{
    private static readonly Regex WordRegex =
        new(@"[\p{L}\p{N}]+(?:[-'’][\p{L}\p{N}]+)*", RegexOptions.Compiled);

    public static IEnumerable<string> GetWords(string text) =>
        WordRegex.Matches(text).Select(m => m.Value);
}
