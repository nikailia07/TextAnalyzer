using System.Text;
using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Сравнение статистики нескольких документов в виде текстовой таблицы.</summary>
public class DocumentComparer
{
    private const int LabelWidth = 34;
    private const int ColumnWidth = 18;
    private const int CommonTopCount = 10;

    public string BuildTable(IReadOnlyList<DocumentInfo> documents)
    {
        if (documents.Count < 2)
        {
            throw new InvalidOperationException("Для сравнения нужно минимум два документа.");
        }

        var sb = new StringBuilder();

        sb.Append("Показатель".PadRight(LabelWidth));
        foreach (var doc in documents)
        {
            sb.Append(Truncate(doc.FileName, ColumnWidth - 2).PadRight(ColumnWidth));
        }
        sb.AppendLine();
        sb.AppendLine(new string('-', LabelWidth + ColumnWidth * documents.Count));

        AddRow(sb, "Символов (с пробелами)", documents, d => d.CharCount.ToString());
        AddRow(sb, "Символов (без пробелов)", documents, d => d.CharCountNoSpaces.ToString());
        AddRow(sb, "Слов", documents, d => d.WordCount.ToString());
        AddRow(sb, "Слов без стоп-слов", documents, d => d.WordsAfterFilter.ToString());
        AddRow(sb, "Уникальных слов", documents, d => d.UniqueWordCount.ToString());
        AddRow(sb, "Предложений", documents, d => d.SentenceCount.ToString());
        AddRow(sb, "Слов в предложении (среднее)", documents, d => d.AverageWordsPerSentence.ToString("F1"));
        AddRow(sb, "Самое частое слово", documents,
            d => d.TopWords.Count > 0 ? $"{d.TopWords[0].Word} ({d.TopWords[0].Count})" : "-");

        var common = documents
            .Select(d => d.TopWords.Take(CommonTopCount).Select(w => w.Word))
            .Aggregate((a, b) => a.Intersect(b))
            .ToList();

        sb.AppendLine();
        sb.AppendLine($"Общие слова из топ-{CommonTopCount} каждого документа: " +
                      (common.Count > 0 ? string.Join(", ", common) : "нет"));

        return sb.ToString();
    }

    private static void AddRow(
        StringBuilder sb, string label, IReadOnlyList<DocumentInfo> documents, Func<DocumentInfo, string> value)
    {
        sb.Append(label.PadRight(LabelWidth));
        foreach (var doc in documents)
        {
            sb.Append(Truncate(value(doc), ColumnWidth - 2).PadRight(ColumnWidth));
        }
        sb.AppendLine();
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 1)] + "…";
}
