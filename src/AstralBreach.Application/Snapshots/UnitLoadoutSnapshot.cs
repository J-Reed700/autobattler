using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// How a unit has been built up: its promotion tier (with the bonuses that tier unlocked and the stats it gives),
/// augments, items, and how far promoted its art shows it.
/// </summary>
public sealed record UnitLoadoutSnapshot(
    int Tier,
    UnlockedTierBonuses UnlockedTierBonuses,
    UnitTierBaselineSnapshot TierBaseline,
    IReadOnlyList<AugmentDefId> AttachedAugments,
    IReadOnlyList<ItemDefId> EquippedItemIds,
    PromotionStage ShownPromotion)
{
    /// <summary>Where the unit stands on its promotion path, which the Domain reads off its tier.</summary>
    public PromotionStage Stage => PromotionTiers.StageOf(Tier);
}
