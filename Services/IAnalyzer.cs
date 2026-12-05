using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Абстракция анализатора: каждый анализатор заполняет свою часть статистики документа.</summary>
public interface IAnalyzer
{
    string Name { get; }

    void Analyze(DocumentInfo document);
}
