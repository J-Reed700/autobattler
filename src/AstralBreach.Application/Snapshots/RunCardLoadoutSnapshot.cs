using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How the run has built up a deck card: its upgrade level, permanent starting tier, bound enchantment, and gear.</summary>
public sealed record RunCardLoadoutSnapshot(
    int UpgradeLevel,
    int StartingTier,
    CardEnchantmentDefinition? Enchantment,
    RunCardGearSnapshot Gear)
{
    public PromotionStage StartingStage => PromotionTiers.StageOf(StartingTier);
}
