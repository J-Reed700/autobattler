using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>One itemized category contributing base or mastery points to a run score.</summary>
public sealed record RunScoreLineSnapshot(RunScoreLineKind Kind, int Count, int Points);
