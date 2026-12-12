namespace AstralBreach.Gate.Repository;

/// <summary>A path that differs between the base and the working tree, and how.</summary>
internal sealed record PathChange(string Path, ChangeKind Kind);
