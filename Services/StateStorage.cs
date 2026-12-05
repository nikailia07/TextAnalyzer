using System.Text.Json;

namespace TextAnalyzer.Services;

/// <summary>Запоминает список загруженных файлов между запусками программы (data/state.json).</summary>
public class StateStorage
{
    private readonly string _path;

    public StateStorage(string? path = null)
    {
        _path = path ?? Path.Combine(AppContext.BaseDirectory, "data", "state.json");
    }

    public List<string> Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return new List<string>();
            }

            return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(_path)) ?? new List<string>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new List<string>();
        }
    }

    public void Save(IEnumerable<string> filePaths)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_path, JsonSerializer.Serialize(filePaths.ToList()));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Не удалось сохранить состояние — работа программы от этого не страдает.
        }
    }
}
