using System.Collections.Immutable;

namespace AstralBreach.Gate.Repository;

/// <summary>
/// What a branch changes: the commit it forks from on the trunk, and every path that differs between that commit and
/// the working tree, committed or not, deleted, or new and untracked.
/// </summary>
internal sealed record ChangeSet(string BaseCommit, ImmutableArray<PathChange> Changes)
{
    /// <summary>The local trunk every branch is measured against when present.</summary>
    public const string Trunk = "main";

    /// <summary>The remote trunk used when local <see cref="Trunk"/> is missing, stale, or equals HEAD.</summary>
    public const string RemoteTrunk = "origin/main";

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

    /// <summary>
    /// The merge-base of HEAD and the trunk, falling back to <see cref="RemoteTrunk"/> when local <see cref="Trunk"/>
    /// is absent, strictly behind <see cref="RemoteTrunk"/>, or points directly at HEAD while <see cref="RemoteTrunk"/> differs.
    /// </summary>
    public static string BaseOf(GitClient git)
    {
        ArgumentNullException.ThrowIfNull(git);
        bool hasLocal = RefExists(git, $"refs/heads/{Trunk}");
        bool hasRemote = RefExists(git, $"refs/remotes/{RemoteTrunk}");
        if (!hasLocal && !hasRemote)
        {
            throw new GateException($"Neither '{Trunk}' nor '{RemoteTrunk}' exists in this repository.");
        }

        if (!hasRemote)
        {
            return MergeBase(git, "HEAD", Trunk);
        }

        if (!hasLocal)
        {
            return MergeBase(git, "HEAD", RemoteTrunk);
        }

        string head = git.Run("rev-parse", "HEAD").Trim();
        string localBase = MergeBase(git, "HEAD", Trunk);
        string remoteBase = MergeBase(git, "HEAD", RemoteTrunk);
        if (localBase == remoteBase)
        {
            return localBase;
        }

        if (localBase == head)
        {
            return remoteBase;
        }

        return MergeBase(git, localBase, remoteBase) == localBase ? remoteBase : localBase;
    }

    private static bool RefExists(GitClient git, string fullRef) =>
        git.Run("for-each-ref", "--format=%(objectname)", fullRef).Trim().Length > 0;

    private static string MergeBase(GitClient git, string left, string right) =>
        git.Run("merge-base", left, right).Trim();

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
