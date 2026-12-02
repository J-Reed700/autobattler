using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record TraitSynergySnapshot(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    string ActiveBonusSummary);
