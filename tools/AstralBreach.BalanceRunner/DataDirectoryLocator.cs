namespace AstralBreach.BalanceRunner;

/// <summary>Finds the repository's <c>data</c> folder from where the runner is started or installed.</summary>
internal static class DataDirectoryLocator
{
    /// <summary>The first <c>data</c> folder holding <c>units.json</c> found walking up from the current directory, then from the runner's own.</summary>
    public static string Locate()
    {
        string[] roots = [Directory.GetCurrentDirectory(), AppContext.BaseDirectory];
        foreach (string root in roots)
        {
            var dir = new DirectoryInfo(root);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "data");
                if (File.Exists(Path.Combine(candidate, "units.json")))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException(
            $"Could not locate 'data/units.json' walking up from '{Directory.GetCurrentDirectory()}' or '{AppContext.BaseDirectory}'.");
    }
}
