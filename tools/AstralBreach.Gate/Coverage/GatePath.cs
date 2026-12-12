namespace AstralBreach.Gate.Coverage;

/// <summary>A path the gate itself is built or started from: it decides what every step reads and runs, so a change to it reaches them all.</summary>
internal sealed record GatePath(string Path) : PathCoverage(Path);
