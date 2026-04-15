using System.Text.Json;

namespace AtasSemanticAdapter.IO;

public static class JsonFileReader
{
    public static JsonDocument ReadDocument(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("JSON file not found.", path);

        var jsonText = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(jsonText))
            throw new InvalidDataException($"JSON file is empty: {path}");

        return JsonDocument.Parse(jsonText);
    }

    public static T ReadFromFile<T>(string path, JsonSerializerOptions options)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("JSON file not found.", path);

        var jsonText = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(jsonText))
            throw new InvalidDataException($"JSON file is empty: {path}");

        var value = JsonSerializer.Deserialize<T>(jsonText, options);
        if (value is null)
            throw new InvalidDataException($"JSON failed to deserialize into {typeof(T).Name}: {path}");

        return value;
    }
}
