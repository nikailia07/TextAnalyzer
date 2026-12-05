using System.Text;
using TextAnalyzer.Models;
using TextAnalyzer.Services;

Console.OutputEncoding = Encoding.UTF8;

var analyzers = new List<IAnalyzer> { new BasicAnalyzer(), new WordFrequencyAnalyzer(new StopWordsProvider()) };
var docs = new List<DocumentInfo>();
foreach (var path in new[] { "samples/sample1.txt", "samples/sample2.txt" })
{
    var d = DocumentLoader.Load(path);
    foreach (var a in analyzers) a.Analyze(d);
    docs.Add(d);
}
Console.WriteLine(new DocumentComparer().BuildTable(docs));