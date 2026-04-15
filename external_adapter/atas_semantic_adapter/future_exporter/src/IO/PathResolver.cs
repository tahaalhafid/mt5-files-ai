namespace AtasRealExporter.IO;

internal static class PathResolver
{
    public static string Resolve(string path, string baseDirectory)
    {
        if (Path.IsPathRooted(path))
            return Path.GetFullPath(path);
        return Path.GetFullPath(Path.Combine(baseDirectory, path));
    }
}
