using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What a card puts into play: the unit it deploys (with that unit's legendary and reforming traits), the
/// augment slot it fills and the Stars it grants.
/// </summary>
public sealed record CardPayloadSnapshot(
    UnitDefId? DeployUnitDefId,
    bool IsLegendaryHero,
    bool IsReforming,
    string? AugmentSlotCategory,
    int StarsGranted);
