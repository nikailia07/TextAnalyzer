using System.Text;
using TextAnalyzer.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

try
{
    new ConsoleMenu().Run();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Критическая ошибка: {ex.Message}");
    Console.ResetColor();
}