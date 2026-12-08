using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// How a unit acts on the battlefield as it stands now: how it moves, how it chooses targets and the ability it casts,
/// each of which a boss's current phase may replace.
/// </summary>
public sealed record UnitBehaviorSnapshot(
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    AbilityDefinition? ActiveAbility);
