using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>One itemized category contributing base or mastery points to a run score.</summary>
public sealed record RunScoreLine(RunScoreLineKind Kind, int Count, int Points);
