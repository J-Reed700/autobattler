using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What a unit is, from its definition: name, class, how it moves and picks targets, its traits, hero status, and footprint.</summary>
public sealed record UnitProfileSnapshot(
    UnitDefId DefId,
    string Name,
    UnitClass UnitClass,
    UnitBehaviorSnapshot Behavior,
    IReadOnlyList<UnitTrait>? Traits,
    bool IsLegendaryHero,
    UnitFootprint Footprint)
{
    public MovementArchetype MovementArchetype => Behavior.MovementArchetype;

    public TargetingPriority TargetingPriority => Behavior.TargetingPriority;
}
