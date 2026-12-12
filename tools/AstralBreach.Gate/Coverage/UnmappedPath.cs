namespace AstralBreach.Gate.Coverage;

/// <summary>A path no step claims and the inert list does not cover: a change to it could affect any step.</summary>
internal sealed record UnmappedPath(string Path) : PathCoverage(Path);
