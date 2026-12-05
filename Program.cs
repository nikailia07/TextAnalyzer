using System.Text;
using TextAnalyzer.Services;

Console.OutputEncoding = Encoding.UTF8;

var doc = DocumentLoader.Load("samples/sample1.txt");
new BasicAnalyzer().Analyze(doc);
Console.WriteLine($"Символов: {doc.CharCount}, слов: {doc.WordCount}, предложений: {doc.SentenceCount}");
new WordFrequencyAnalyzer(new StopWordsProvider()).Analyze(doc);
foreach (var w in doc.TopWords.Take(10))
    Console.WriteLine($"{w.Word} — {w.Count}");
    var searcher = new PatternSearcher();
Console.WriteLine($"Найдено 'курс': {searcher.SearchPhrase(doc, "курс").Count}");
foreach (var m in searcher.SearchRegex(doc, @"\bкурс\w*"))
    Console.WriteLine(m.Context);