namespace AstralBreach.Gate.Repository;

/// <summary>
/// The working tree as the next commit would take it: tracked files and untracked files git does not ignore, each
/// hashed from its bytes on disk, so an uncommitted edit or a new file changes a fingerprint. Ignored files (build
/// output, scratch recordings) never reach a commit and are left out. A tracked file deleted from disk is absent.
/// </summary>
internal sealed class WorkingTreeSnapshot(string root, SnapshotIndex index) : RepositorySnapshot(index)
{
    public string Root { get; } = root;

    public static WorkingTreeSnapshot Load(GitClient git)
    {
        ArgumentNullException.ThrowIfNull(git);
        string[] paths =
        [
            .. GitClient.NulSeparated(git.Run("ls-files", "-z", "--cached", "--others", "--exclude-standard", "--deduplicate"))
                .Where(path => File.Exists(Path.Combine(git.WorkingDirectory, path))),
        ];
        return new WorkingTreeSnapshot(git.WorkingDirectory, new SnapshotIndex(paths.Zip(BlobIds(git, paths), KeyValuePair.Create)));
    }

    public override string ReadText(string path) => File.ReadAllText(Path.Combine(Root, path));

    /// <summary>
    /// Hashes the files as they are on disk (<c>--no-filters</c>: no line-ending conversion), so a recording that
    /// differs only in its line endings, which the goldens compare byte for byte, differs here too.
    /// </summary>
    private static string[] BlobIds(GitClient git, string[] paths)
    {
        string[] unlistable = [.. paths.Where(path => path.Contains('\n', StringComparison.Ordinal))];
        if (unlistable.Length > 0)
        {
            throw new GateException($"Cannot hash '{unlistable[0]}': git hash-object reads one path per line.");
        }

        if (paths.Length == 0)
        {
            return [];
        }

        string[] ids = git.RunWithInput(string.Join('\n', paths) + "\n", "hash-object", "--no-filters", "--stdin-paths")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return ids.Length == paths.Length
            ? ids
            : throw new GateException($"git hash-object returned {ids.Length} ids for {paths.Length} files.");
    }
}
