using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>What a Void Market card costs over its rarity's price for what it arrives with: an upgrade and a promotion each mark it up.</summary>
public static class ShopCardMarkup
{
    private const double UpgradedPriceMarkup = 1.20;
    private const double VeteranPriceMarkup = 1.60;

    /// <summary>The factor on the rarity's price for a card that is <paramref name="upgraded"/> and arrives at <paramref name="startingTier"/>.</summary>
    public static double For(bool upgraded, int startingTier) =>
        (upgraded ? UpgradedPriceMarkup : 1.0) * (PromotionTiers.IsPromoted(startingTier) ? VeteranPriceMarkup : 1.0);
}
