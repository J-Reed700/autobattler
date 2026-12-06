using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The floor dimensions and required encounter tiers for an act's star-chart.</summary>
public sealed record ActMapSpec(
    int TotalFloors,
    int LanesPerFloor,
    int BossFloor,
    ImmutableArray<EncounterTier> RequiredEncounterTiers);
