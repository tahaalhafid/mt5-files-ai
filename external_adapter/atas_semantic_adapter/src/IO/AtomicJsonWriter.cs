using System.Text;
using System.Text.Json;

namespace AtasSemanticAdapter.IO;

public static class AtomicJsonWriter
{
    public static void WriteAtomic<T>(string outputPath, T payload, JsonSerializerOptions options)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException($"Cannot resolve output directory for: {outputPath}");

        Directory.CreateDirectory(directory);

        var tempPath = Path.Combine(directory, $"{Path.GetFileName(outputPath)}.{Guid.NewGuid():N}.tmp");
        var json = JsonSerializer.Serialize(payload, options);
        File.WriteAllText(tempPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        try
        {
            if (File.Exists(outputPath))
            {
                File.Replace(tempPath, outputPath, destinationBackupFileName: null);
            }
            else
            {
                File.Move(tempPath, outputPath);
            }
        }
        catch
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
            throw;
        }
    }
}
