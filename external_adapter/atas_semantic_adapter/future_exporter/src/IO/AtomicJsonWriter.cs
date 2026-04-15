using System.Text;
using System.Text.Json;

namespace AtasRealExporter.IO;

internal static class AtomicJsonWriter
{
    public static void WriteAtomic<T>(string path, T payload, JsonSerializerOptions options, string tempSuffix)
    {
        var directory = Path.GetDirectoryName(path);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException($"Invalid output path: {path}");

        Directory.CreateDirectory(directory);

        var safeTempSuffix = string.IsNullOrWhiteSpace(tempSuffix) ? ".tmp" : tempSuffix.Trim();
        var tempName = $"{Path.GetFileName(path)}.{Guid.NewGuid():N}{safeTempSuffix}";
        var tempPath = Path.Combine(directory, tempName);

        var json = JsonSerializer.Serialize(payload, options);
        File.WriteAllText(tempPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        try
        {
            if (File.Exists(path))
                File.Replace(tempPath, path, null);
            else
                File.Move(tempPath, path);
        }
        catch
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
            throw;
        }
    }
}
