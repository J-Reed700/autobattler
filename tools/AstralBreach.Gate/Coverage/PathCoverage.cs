namespace AstralBreach.Gate.Coverage;

/// <summary>How the gate accounts for one path: steps read it, no step reads it and why, or nobody knows.</summary>
internal abstract record PathCoverage(string Path);
