using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A kind of unit: its stats, how it moves and picks targets, and what it does in battle.</summary>
/// <param name="Id">The unit's ID.</param>
/// <param name="Name">The name the unit is shown by.</param>
/// <param name="UnitClass">The unit's class.</param>
/// <param name="MovementArchetype">How the unit moves on the board.</param>
/// <param name="TargetingPriority">Which enemy the unit picks to attack.</param>
/// <param name="BaseStats">The unit's stats before any bonus.</param>
/// <param name="Reforming">
/// Whether the unit's card goes to the discard pile when the unit dies, to be drawn again, rather than fracturing
/// for the rest of the battle.
/// </param>
/// <param name="InnateTriggers">
/// The triggers every unit of this kind listens with from the moment it is placed; empty for a unit with none.
/// </param>
/// <param name="ActiveAbility">The ability the unit casts; null for a unit without one.</param>
/// <param name="Traits">The unit's traits; null for a unit with none.</param>
/// <param name="IsLegendaryHero">Whether the unit is a legendary hero.</param>
/// <param name="CommandPhaseEnergyBonus">The Energy the unit adds to each command phase while it is on the board.</param>
/// <param name="Tier2UnlockTriggerId">
/// The augment the unit gains on reaching tier 2; null for a unit that gains its movement archetype's.
/// </param>
/// <param name="Tier2BonusSummary">What reaching tier 2 adds, in words; null for the standard text.</param>
/// <param name="Tier3BonusSummary">What reaching tier 3 adds, in words; null for the standard text.</param>
public sealed record UnitDefinition(
    UnitDefId Id,
    string Name,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    UnitStats BaseStats,
    bool Reforming,
    IReadOnlyList<TriggerDefinition> InnateTriggers,
    AbilityDefinition? ActiveAbility = null,
    IReadOnlyList<UnitTrait>? Traits = null,
    bool IsLegendaryHero = false,
    int CommandPhaseEnergyBonus = 0,
    AugmentDefId? Tier2UnlockTriggerId = null,
    string? Tier2BonusSummary = null,
    string? Tier3BonusSummary = null)
{
    /// <summary>Whether the unit carries <paramref name="trait"/>.</summary>
    public bool HasTrait(UnitTrait trait) => Traits is not null && Traits.Contains(trait);
}
