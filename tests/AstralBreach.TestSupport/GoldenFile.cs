namespace AstralBreach.TestSupport;

/// <summary>
/// Compares generated text with a checked-in golden file, <c>tests/&lt;test project&gt;/Golden/&lt;name&gt;.golden.txt</c>,
/// as <see cref="GoldenFolder"/> does: a mismatch writes <c>*.actual.txt</c> (git-ignored) next to it for diffing,
/// and setting <c>ASTRAL_UPDATE_GOLDEN=1</c> rewrites the golden file instead.
/// </summary>
public static class GoldenFile
{
    private const string GoldenFolderName = "Golden";

    /// <param name="testProject">The folder under <c>tests/</c> that owns the golden, such as <c>AstralBreach.Audio.Tests</c>.</param>
    /// <param name="name">The golden's file name without <c>.golden.txt</c>.</param>
    /// <param name="lines">The generated text, one entry per line.</param>
    public static void AssertMatches(string testProject, string name, IReadOnlyList<string> lines) =>
        // The checked-in folder itself, not a build-output copy, so a run straight after regenerating (or with
        // --no-build) never compares against a stale copy.
        AssertMatchesIn(GoldenDirectory(testProject), name, lines);

    /// <summary>
    /// Compares with the golden in <paramref name="goldenDirectory"/>, in the mode <see cref="GoldenFolder.UpdateVariable"/>
    /// asks for; its own tests point it at a temporary folder.
    /// </summary>
    internal static void AssertMatchesIn(string goldenDirectory, string name, IReadOnlyList<string> lines)
    {
        GoldenMode mode = GoldenFolder.ModeFrom(Environment.GetEnvironmentVariable(GoldenFolder.UpdateVariable));
        new GoldenFolder(goldenDirectory, mode).AssertMatches(name, lines);
    }

    /// <summary>A test project that does not exist fails here, rather than silently creating a stray golden.</summary>
    private static string GoldenDirectory(string testProject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(testProject);
        string projectDirectory = Path.Combine(RepositoryRoot.Find(), "tests", testProject);
        if (!Directory.Exists(projectDirectory))
        {
            throw new DirectoryNotFoundException($"No test project folder '{projectDirectory}'.");
        }

        return Path.Combine(projectDirectory, GoldenFolderName);
    }
}
