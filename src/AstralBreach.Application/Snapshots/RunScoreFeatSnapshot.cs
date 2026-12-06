using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A bonus tactical feat awarded to a completed expedition.</summary>
public sealed record RunScoreFeatSnapshot(RunScoreFeatKind Kind, int Points);
