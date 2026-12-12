using System.Collections.Immutable;

namespace AstralBreach.Gate.Repository;

/// <summary>
/// What a branch changes: the commit it forks from on the trunk, and every path that differs between that commit and
/// the working tree, committed or not, deleted, or new and untracked.
/// </summary>
internal sealed record ChangeSet(string BaseCommit, ImmutableArray<PathChange> Changes)
{
    /// <summary>The trunk every branch is measured against.</summary>
    public const string Trunk = "main";

    public static ChangeSet Of(GitClient git)
    {
        ArgumentNullException.ThrowIfNull(git);
        string baseCommit = BaseOf(git);
        IEnumerable<PathChange> tracked = Statuses(GitClient.NulSeparated(git.Run("diff", "--name-status", "-z", "--no-renames", baseCommit)));
        IEnumerable<PathChange> untracked = GitClient.NulSeparated(git.Run("ls-files", "-z", "--others", "--exclude-standard"))
            .Select(path => new PathChange(path, ChangeKind.Added));
        return new ChangeSet(
            baseCommit,
            [.. tracked.Concat(untracked).DistinctBy(change => change.Path, StringComparer.Ordinal).OrderBy(change => change.Path, StringComparer.Ordinal)]);
    }

    /// <summary>The merge-base of HEAD and the trunk.</summary>
    public static string BaseOf(GitClient git)
    {
        ArgumentNullException.ThrowIfNull(git);
        return git.Run("merge-base", "HEAD", Trunk).Trim();
    }

    /// <summary>Reads <c>git diff --name-status -z</c>: a status, then its path, each ended by a NUL.</summary>
    private static IEnumerable<PathChange> Statuses(IReadOnlyList<string> fields) =>
        fields.Count % 2 == 0
            ? fields.Chunk(2).Select(pair => new PathChange(pair[1], KindOf(pair[0], pair[1])))
            : throw new GateException("git diff --name-status printed a status without its path.");

    private static ChangeKind KindOf(string status, string path) => status switch
    {
        "A" => ChangeKind.Added,
        "D" => ChangeKind.Deleted,
        "M" or "T" => ChangeKind.Edited,
        _ => throw new GateException($"git diff reports {path} as '{status}', which the gate cannot plan for; resolve the merge first."),
    };
}
