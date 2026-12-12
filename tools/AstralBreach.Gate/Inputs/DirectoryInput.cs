using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>Every file inside a folder, at any depth, by content.</summary>
internal sealed record DirectoryInput(string Directory) : InputSpec
{
    public override bool Claims(string path) => RepositoryPath.IsUnder(path, Directory);

    public override IEnumerable<string> FingerprintLines(RepositorySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.FilesUnder(Directory).Select(path => ContentLine(snapshot, path));
    }

    public override string Describe() => $"{Directory}/";
}
