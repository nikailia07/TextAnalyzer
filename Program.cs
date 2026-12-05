using System.Text;
using TextAnalyzer.Services;

Console.OutputEncoding = Encoding.UTF8;

var doc = DocumentLoader.Load("samples/sample1.txt");
Console.WriteLine($"Файл: {doc.FileName}, символов: {doc.Text.Length}");