using System.Collections.Immutable;

namespace AstralBreach.Gate.Repository;

/// <summary>
/// One state of the repository the input map reads: a working tree or a commit. It lists the files with their blob
/// ids, which fingerprints are made of, and reads a file's text, which the map needs for project files.
/// </summary>
internal abstract class RepositorySnapshot(SnapshotIndex index)
{
    public ImmutableArray<string> Paths => index.Paths;

    public bool Contains(string path) => index.Contains(path);

    public string BlobOf(string path) => index.BlobOf(path);

    public IEnumerable<string> FilesUnder(string directory) => index.FilesUnder(directory);

    /// <summary>The files directly inside <paramref name="directory"/>, not in its subfolders.</summary>
    public IEnumerable<string> FilesIn(string directory) =>
        index.FilesUnder(directory).Where(path => RepositoryPath.ParentOf(path) == directory);

    public abstract string ReadText(string path);
}
