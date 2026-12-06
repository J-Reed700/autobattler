using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>A bonus tactical feat earned by a completed expedition.</summary>
public sealed record RunScoreFeat(RunScoreFeatKind Kind, int Points);
