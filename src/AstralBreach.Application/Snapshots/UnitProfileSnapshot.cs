using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What a unit is: its name and class, how it acts as it stands now, its traits, hero status and footprint. Everything but
/// its behavior comes from its definition alone.
/// </summary>
public sealed record UnitProfileSnapshot(
    UnitDefId DefId,
    string Name,
    UnitClass UnitClass,
    UnitBehaviorSnapshot Behavior,
    IReadOnlyList<UnitTrait> Traits,
    bool IsLegendaryHero,
    UnitLookSnapshot Look)
{
    public MovementArchetype MovementArchetype => Behavior.MovementArchetype;

    public TargetingPriority TargetingPriority => Behavior.TargetingPriority;

    public UnitFootprint Footprint => Look.Footprint;

    public WeaponVfxKind WeaponVfx => Look.WeaponVfx;
}
