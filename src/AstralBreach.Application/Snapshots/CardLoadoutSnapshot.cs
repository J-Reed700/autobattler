using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How the run has modified a card: its upgrade level, permanent starting tier, enchantment and equipped items.</summary>
public sealed record CardLoadoutSnapshot(
    int UpgradeLevel,
    int StartingTier,
    EnchantmentDefId? EnchantmentId,
    string? EnchantmentName,
    IReadOnlyList<ItemDefId> EquippedItemIds)
{
    public PromotionStage StartingStage => PromotionTiers.StageOf(StartingTier);
}
