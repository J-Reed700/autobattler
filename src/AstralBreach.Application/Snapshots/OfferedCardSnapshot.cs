using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card offered to the player, the upgrade level and starting tier it comes with, the Energy it would cost to play,
/// and whether it is a hero as <see cref="CardDefinition.IsHero"/> judges it.
/// </summary>
public sealed record OfferedCardSnapshot(
    CardDefId CardDefId,
    int UpgradeLevel,
    int StartingTier,
    EnergyCostSnapshot Cost,
    bool IsHero)
{
    public PromotionStage StartingStage => PromotionTiers.StageOf(StartingTier);
}
