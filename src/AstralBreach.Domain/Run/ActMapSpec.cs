using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The floor dimensions, milestone floors, sector spans, and required encounter tiers for an act's star-chart.</summary>
public sealed record ActMapSpec(
    int TotalFloors,
    int LanesPerFloor,
    int BossFloor,
    int? MidActVaultFloor,
    int? PreBossForgeFloor,
    ImmutableArray<ActMapSectorSpan> SectorSpans,
    ImmutableArray<EncounterTier> RequiredEncounterTiers);
