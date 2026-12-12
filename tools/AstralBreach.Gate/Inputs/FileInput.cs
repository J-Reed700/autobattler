using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>One file by content. While it is absent it adds nothing, so creating it changes the fingerprint.</summary>
internal sealed record FileInput(string Path) : InputSpec
{
    public override bool Claims(string path) => string.Equals(path, Path, StringComparison.Ordinal);

    public override IEnumerable<string> FingerprintLines(RepositorySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Contains(Path) ? [ContentLine(snapshot, Path)] : [];
    }

    public override string Describe() => Path;
}
