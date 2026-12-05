using System.Text;
using TextAnalyzer.Models;

namespace TextAnalyzer.Services;

/// <summary>Загрузка текстового файла с проверками. Кодировка: UTF-8, при ошибке декодирования — Windows-1251.</summary>
public static class DocumentLoader
{
    private const long MaxFileSizeBytes = 50L * 1024 * 1024;

    static DocumentLoader()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static DocumentInfo Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не указан.");
        }

        path = path.Trim().Trim('"');

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файл не найден: {path}");
        }

        var info = new FileInfo(path);
        if (info.Length == 0)
        {
            throw new InvalidDataException("Файл пуст.");
        }

        if (info.Length > MaxFileSizeBytes)
        {
            throw new InvalidDataException("Файл слишком большой (максимум 50 МБ).");
        }

        string text = ReadText(path);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidDataException("Файл не содержит текста.");
        }

        return new DocumentInfo(Path.GetFullPath(path), text);
    }

    private static string ReadText(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        string text;

        try
        {
            text = new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            text = Encoding.GetEncoding(1251).GetString(bytes);
        }

        return text.TrimStart('﻿');
    }
}
