namespace AstralBreach.Gate.Repository;

/// <summary>Runs git in one checkout. Every call either answers or throws; nothing reads a failure as "no files".</summary>
internal sealed class GitClient(string workingDirectory)
{
    private const string Git = "git";

    public string WorkingDirectory { get; } = workingDirectory;

    public string Run(params string[] arguments) => CapturedProcess.Run(Git, WorkingDirectory, arguments);

    public string RunWithInput(string standardInput, params string[] arguments) =>
        CapturedProcess.RunWithInput(Git, WorkingDirectory, standardInput, arguments);

    /// <summary>The entries of output that git separated with NUL bytes (its <c>-z</c> form, which never quotes a path).</summary>
    public static IReadOnlyList<string> NulSeparated(string output)
    {
        ArgumentNullException.ThrowIfNull(output);
        return output.Split('\0', StringSplitOptions.RemoveEmptyEntries);
    }
}
