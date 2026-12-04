namespace UnitForge.Harness;

/// <summary>Resolves harness-relative paths without mutating process-wide current directory.</summary>
internal static class HarnessPaths
{
    private static readonly Lazy<string> DetectedHarnessDir = new(FindHarnessDirectory);

    public static string HarnessDir => DetectedHarnessDir.Value;

    public static string ResolveRigPath(string rigPath)
    {
        if (Path.IsPathRooted(rigPath) || File.Exists(rigPath))
        {
            return rigPath;
        }

        string candidate = Path.GetFullPath(Path.Combine(HarnessDir, rigPath));
        return File.Exists(candidate) ? candidate : rigPath;
    }

    public static string ResolveUnitForgePath(string? explicitPath, string relativeToHarness, string relativeToUnitForge)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath))
        {
            return explicitPath;
        }

        if (File.Exists(relativeToHarness))
        {
            return relativeToHarness;
        }

        if (File.Exists(relativeToUnitForge))
        {
            return relativeToUnitForge;
        }

        return Path.GetFullPath(Path.Combine(HarnessDir, relativeToHarness));
    }

    private static string FindHarnessDirectory()
    {
        foreach (string? root in new[] { Path.GetDirectoryName(typeof(HarnessPaths).Assembly.Location), Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            if (TryFindHarnessAbove(root) is { } found)
            {
                return found;
            }
        }

        return Directory.GetCurrentDirectory();
    }

    private static string? TryFindHarnessAbove(string? start)
    {
        if (string.IsNullOrWhiteSpace(start))
        {
            return null;
        }

        for (DirectoryInfo? dir = new(start); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Harness.csproj")))
            {
                return dir.FullName;
            }

            string nested = Path.Combine(dir.FullName, "art", "unitforge", "harness");
            if (File.Exists(Path.Combine(nested, "Harness.csproj")))
            {
                return nested;
            }
        }

        return null;
    }
}
