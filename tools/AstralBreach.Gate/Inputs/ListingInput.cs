using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>
/// The names, not the contents, of the files directly in a folder that end with a suffix: what a step reads when it
/// only checks which files exist there, as the client goldens' orphan check does.
/// </summary>
internal sealed record ListingInput(string Directory, string Suffix) : InputSpec
{
    public override bool Claims(string path) =>
        RepositoryPath.ParentOf(path) == Directory && path.EndsWith(Suffix, StringComparison.Ordinal);

    /// <summary>A file appearing or going changes the listing; an edit leaves its name as it was.</summary>
    public override bool IsChangedBy(PathChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return change.Kind != ChangeKind.Edited && Claims(change.Path);
    }

    public override IEnumerable<string> FingerprintLines(RepositorySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.FilesIn(Directory).Where(Claims).Select(path => $"name {path}");
    }

    public override string Describe() => $"the names of {Directory}/*{Suffix}";
}
