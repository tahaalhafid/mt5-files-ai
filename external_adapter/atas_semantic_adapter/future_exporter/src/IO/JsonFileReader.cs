using System.Text.Json;

namespace AtasRealExporter.IO;

internal static class JsonFileReader
{
    public static T ReadFromFile<T>(string path, JsonSerializerOptions options)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("JSON file not found.", path);

        var json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException($"JSON file is empty: {path}");

        var value = JsonSerializer.Deserialize<T>(json, options);
        if (value is null)
            throw new InvalidDataException($"Could not parse JSON file: {path}");
        return value;
    }

    public static JsonDocument ReadDocument(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("JSON file not found.", path);

        var json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException($"JSON file is empty: {path}");

        return JsonDocument.Parse(json);
    }
}
