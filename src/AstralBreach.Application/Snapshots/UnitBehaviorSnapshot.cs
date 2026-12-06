using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How a unit moves and chooses targets on the battlefield.</summary>
public sealed record UnitBehaviorSnapshot(
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority);
