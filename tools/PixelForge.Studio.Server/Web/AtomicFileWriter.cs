namespace PixelForge.Studio.Server.Web;

/// <summary>Writes files atomically via a temporary sibling file and replace move.</summary>
public static class AtomicFileWriter
{
    /// <summary>Atomically writes <paramref name="content"/> to <paramref name="path"/>.</summary>
    public static void WriteAllText(string path, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(content);
        string dir = Path.GetDirectoryName(path)
            ?? throw new ArgumentException($"Path '{path}' has no parent directory.", nameof(path));
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        File.WriteAllText(tmp, content);
        File.Move(tmp, path, overwrite: true);
    }
}
