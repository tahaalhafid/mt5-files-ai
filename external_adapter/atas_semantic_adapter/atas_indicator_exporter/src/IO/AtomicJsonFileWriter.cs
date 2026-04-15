using System.Text.Json;

namespace AtasObservationExporter.IO;

internal static class AtomicJsonFileWriter
{
    public static void WriteAtomic<T>(string outputPath, T value, JsonSerializerOptions options, string tempSuffix)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
            throw new InvalidOperationException("Output path is missing.");

        var targetPath = Path.GetFullPath(outputPath);
        var targetDir = Path.GetDirectoryName(targetPath);
        if (string.IsNullOrWhiteSpace(targetDir))
            throw new InvalidOperationException("Output directory is missing.");

        Directory.CreateDirectory(targetDir);

        var tempPath = targetPath + (string.IsNullOrWhiteSpace(tempSuffix) ? ".tmp" : tempSuffix);
        var json = JsonSerializer.Serialize(value, options);
        File.WriteAllText(tempPath, json);

        if (File.Exists(targetPath))
        {
            var backupPath = targetPath + ".bak";
            File.Replace(tempPath, targetPath, backupPath, ignoreMetadataErrors: true);
            if (File.Exists(backupPath))
                File.Delete(backupPath);
        }
        else
        {
            File.Move(tempPath, targetPath);
        }
    }
}
