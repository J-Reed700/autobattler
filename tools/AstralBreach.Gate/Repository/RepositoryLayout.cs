namespace AstralBreach.Gate.Repository;

/// <summary>
/// Where a checkout lives: its root, and the git directory every worktree of the repository shares, which holds the
/// gate's cache so a pass in one worktree counts in all of them.
/// </summary>
internal sealed record RepositoryLayout(string Root, string CommonDirectory)
{
    private const int AnswerCount = 2;

    public static RepositoryLayout Discover(string startDirectory)
    {
        string[] answers = new GitClient(startDirectory)
            .Run("rev-parse", "--path-format=absolute", "--show-toplevel", "--git-common-dir")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return answers.Length == AnswerCount
            ? new RepositoryLayout(answers[0], answers[1])
            : throw new GateException($"git rev-parse gave {answers.Length} answers in {startDirectory}, not {AnswerCount}.");
    }
}
