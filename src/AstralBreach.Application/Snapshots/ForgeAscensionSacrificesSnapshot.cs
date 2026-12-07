using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// Which kind of asset sacrifice the open Forge Camp's Ascension tribute demands, and the owned gear or relics that can
/// pay it. Card sacrifices vary by target unit and live on each <see cref="ForgeAscensionOptionSnapshot"/>.
/// </summary>
public sealed record ForgeAscensionSacrificesSnapshot(
    bool RequiresCard,
    bool RequiresGear,
    bool RequiresRelic,
    bool DeckCanLoseCard,
    IReadOnlyList<GearSacrificeTarget> EligibleGear,
    IReadOnlyList<RelicDefId> EligibleRelics);
