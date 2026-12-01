using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>What kind of unit a unit is, and how it moves and picks targets.</summary>
/// <param name="UnitClass">The unit's class.</param>
/// <param name="MovementArchetype">How the unit moves on the board.</param>
/// <param name="TargetingPriority">Which enemy the unit picks to attack.</param>
/// <param name="Traits">The unit's traits; null for a unit with none.</param>
/// <param name="IsLegendaryHero">Whether the unit is a legendary hero.</param>
public sealed record UnitProfile(
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    IReadOnlyList<UnitTrait>? Traits = null,
    bool IsLegendaryHero = false)
{
    /// <summary>Whether the unit carries <paramref name="trait"/>.</summary>
    public bool HasTrait(UnitTrait trait) => Traits is not null && Traits.Contains(trait);
}
