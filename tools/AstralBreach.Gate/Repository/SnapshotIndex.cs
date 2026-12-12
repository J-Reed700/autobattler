using System.Collections.Frozen;
using System.Collections.Immutable;

namespace AstralBreach.Gate.Repository;

/// <summary>
/// The files of one state of the repository and the git blob id of each, sorted ordinally so the files under a
/// folder are one contiguous run.
/// </summary>
internal sealed class SnapshotIndex
{
    private readonly FrozenDictionary<string, string> _blobs;

    public SnapshotIndex(IEnumerable<KeyValuePair<string, string>> blobsByPath)
    {
        _blobs = blobsByPath.ToFrozenDictionary(StringComparer.Ordinal);
        Paths = [.. _blobs.Keys.Order(StringComparer.Ordinal)];
    }

    public ImmutableArray<string> Paths { get; }

    public bool Contains(string path) => _blobs.ContainsKey(path);

    public string BlobOf(string path) =>
        _blobs.TryGetValue(path, out string? blob) ? blob : throw new GateException($"{path} is not in this snapshot.");

    /// <summary>Every file inside <paramref name="directory"/>, at any depth; the root holds them all.</summary>
    public IEnumerable<string> FilesUnder(string directory)
    {
        if (directory.Length == 0)
        {
            return Paths;
        }

        string prefix = directory + "/";
        int first = FirstAtOrAfter(prefix);
        return Paths.Skip(first).TakeWhile(path => path.StartsWith(prefix, StringComparison.Ordinal));
    }

    private int FirstAtOrAfter(string prefix)
    {
        int index = Paths.BinarySearch(prefix, StringComparer.Ordinal);
        return index >= 0 ? index : ~index;
    }
}
