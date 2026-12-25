using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>What kind of unit a unit is, and how it moves and picks targets.</summary>
/// <param name="UnitClass">The unit's class.</param>
/// <param name="MovementArchetype">How the unit moves on the board.</param>
/// <param name="TargetingPriority">Which enemy the unit picks to attack.</param>
/// <param name="Traits">The unit's traits; empty for a unit with none.</param>
/// <param name="IsLegendaryHero">Whether the unit is a legendary hero.</param>
/// <param name="SwarmSummonFor">
/// The side whose Swarm synergy leaves this unit where one of the side's units falls; null for a unit that is no
/// side's swarm summon. The content states exactly one unit for each side.
/// </param>
/// <param name="Footprint">How many hexes the unit occupies on the battlefield.</param>
public sealed record UnitProfile(
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    ImmutableArray<UnitTrait> Traits,
    UnitFootprint Footprint,
    bool IsLegendaryHero = false,
    Faction? SwarmSummonFor = null)
{
    /// <summary>The weapon effect profile this unit fires in battle; required in content JSON and validated at startup.</summary>
    public WeaponVfxKind? WeaponVfx { get; init; }

    /// <summary>Whether the unit carries <paramref name="trait"/>.</summary>
    public bool HasTrait(UnitTrait trait) => Traits.Contains(trait);
}
