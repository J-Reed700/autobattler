using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card for sale at the upgrade level and starting tier it comes with, and the Energy it would cost to play; an exotic
/// card comes from outside the commander's faction.
/// </summary>
public sealed record ShopCardOfferSnapshot(
    int OfferIndex,
    OfferedCardSnapshot Card,
    ShopPriceSnapshot Price,
    bool IsPurchased,
    bool IsExotic)
{
    public CardDefId CardDefId => Card.CardDefId;

    public int UpgradeLevel => Card.UpgradeLevel;

    public int StartingTier => Card.StartingTier;

    public PromotionStage StartingStage => Card.StartingStage;

    public EnergyCostSnapshot Cost => Card.Cost;
}
