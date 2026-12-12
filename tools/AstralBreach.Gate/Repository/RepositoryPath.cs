namespace AstralBreach.Gate.Repository;

/// <summary>
/// Paths as the gate names them: relative to the repository root, separated by '/', with no "." or ".." segment.
/// The root itself is the empty string. Git lists paths this way, so they compare ordinally on every platform.
/// </summary>
internal static class RepositoryPath
{
    public const string Root = "";

    public static string ParentOf(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        int slash = path.LastIndexOf('/');
        return slash < 0 ? Root : path[..slash];
    }

    public static string NameOf(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return path[(path.LastIndexOf('/') + 1)..];
    }

    public static string Combine(string directory, string relative)
    {
        ArgumentNullException.ThrowIfNull(directory);
        return directory.Length == 0 ? relative : directory + "/" + relative;
    }

    /// <summary>Whether <paramref name="path"/> lies inside <paramref name="directory"/>; everything lies inside the root.</summary>
    public static bool IsUnder(string path, string directory)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(directory);
        return directory.Length == 0 || path.StartsWith(directory + "/", StringComparison.Ordinal);
    }

    /// <summary>The directory itself, then each folder above it, ending with the root.</summary>
    public static IEnumerable<string> SelfAndAncestors(string directory)
    {
        ArgumentNullException.ThrowIfNull(directory);
        string current = directory;
        while (current.Length > 0)
        {
            yield return current;
            current = ParentOf(current);
        }

        yield return Root;
    }

    /// <summary>
    /// Resolves <paramref name="relative"/>, which may use '\' and hold "." and ".." segments, against
    /// <paramref name="directory"/>. False when it climbs above the root.
    /// </summary>
    public static bool TryResolve(string directory, string relative, out string resolved)
    {
        ArgumentNullException.ThrowIfNull(directory);
        ArgumentNullException.ThrowIfNull(relative);
        List<string> segments = [.. directory.Split('/', StringSplitOptions.RemoveEmptyEntries)];
        foreach (string segment in relative.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    resolved = Root;
                    return false;
                }

                segments.RemoveAt(segments.Count - 1);
            }
            else if (segment != ".")
            {
                segments.Add(segment);
            }
        }

        resolved = string.Join('/', segments);
        return true;
    }
}
