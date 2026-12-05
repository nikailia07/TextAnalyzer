using System.Text;
using TextAnalyzer.Services;

Console.OutputEncoding = Encoding.UTF8;

var doc = DocumentLoader.Load("samples/sample1.txt");
new BasicAnalyzer().Analyze(doc);
Console.WriteLine($"Символов: {doc.CharCount}, слов: {doc.WordCount}, предложений: {doc.SentenceCount}");