using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>A trait a side's living units carry, how far its synergy is active, and the bonuses the side earns by it.</summary>
public readonly record struct ActiveTraitSynergy(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    TraitBonusTable Bonuses);
