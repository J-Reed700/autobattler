namespace AstralBreach.Gate.Coverage;

/// <summary>A path the inert list says no step reads.</summary>
internal sealed record InertMatch(string Path, string Reason) : PathCoverage(Path);
