using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Which threshold a transition opens, and whether the player may extract there instead of going on.</summary>
public sealed record ActTransitionThresholdSnapshot(ActTransitionKind Kind, bool CanExtract);
