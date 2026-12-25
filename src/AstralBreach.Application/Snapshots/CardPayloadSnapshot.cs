using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What a card puts into play: the unit it deploys (with that unit's legendary and reforming traits), the
/// slot its augment fills and the Embers it grants. <see cref="AugmentSlot"/> is null only for a card that carries
/// no augment; every augment fills one.
/// </summary>
public sealed record CardPayloadSnapshot(
    UnitDefId? DeployUnitDefId,
    bool IsLegendaryHero,
    bool IsReforming,
    ArmamentSlot? AugmentSlot,
    int EmbersGranted);
