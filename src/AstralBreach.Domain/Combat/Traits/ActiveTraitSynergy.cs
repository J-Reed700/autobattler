using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

public readonly record struct ActiveTraitSynergy(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    string ActiveBonusSummary);
