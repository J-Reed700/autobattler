namespace AstralBreach.Gate.Repository;

/// <summary>
/// The repository as one commit holds it, read from git's object store without checking it out: the A/B run
/// fingerprints the base side this way, so a base whose report is cached needs no scratch worktree.
/// </summary>
internal sealed class CommitSnapshot(GitClient git, SnapshotIndex index) : RepositorySnapshot(index)
{
    private const string BlobType = "blob";

    public static CommitSnapshot Load(GitClient git, string commit)
    {
        ArgumentNullException.ThrowIfNull(git);
        var blobs = new List<KeyValuePair<string, string>>();
        foreach (string entry in GitClient.NulSeparated(git.Run("ls-tree", "-r", "-z", "--full-tree", commit)))
        {
            // "<mode> <type> <object>\t<path>"
            int tab = entry.IndexOf('\t', StringComparison.Ordinal);
            string[] fields = entry[..tab].Split(' ');
            if (fields[1] != BlobType)
            {
                throw new GateException($"{entry[(tab + 1)..]} in {commit} is a {fields[1]}, which the input map cannot read.");
            }

            blobs.Add(KeyValuePair.Create(entry[(tab + 1)..], fields[2]));
        }

        return new CommitSnapshot(git, new SnapshotIndex(blobs));
    }

    public override string ReadText(string path) => git.Run("cat-file", BlobType, BlobOf(path));
}
