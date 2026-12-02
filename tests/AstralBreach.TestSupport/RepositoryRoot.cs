namespace AstralBreach.TestSupport;

/// <summary>Where the checkout is, for tests that read or write files in it rather than in their build output.</summary>
public static class RepositoryRoot
{
    private const string SolutionFile = "AstralBreach.slnx";

    /// <summary>The nearest ancestor of the test binaries that holds the solution file.</summary>
    public static string Find()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFile)))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException($"No {SolutionFile} above '{AppContext.BaseDirectory}'.");
    }
}
