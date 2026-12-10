using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>What a Void Market card costs over its rarity's price for what it arrives with: an upgrade and a promotion each mark it up.</summary>
public static class ShopCardMarkup
{
    private const double UpgradedPriceMarkup = 1.20;
    private const double VeteranPriceMarkup = 1.60;
    private const double ApexPriceMarkup = 2.20;

    /// <summary>The factor on the rarity's price for a card that is <paramref name="upgraded"/> and arrives at <paramref name="startingTier"/>.</summary>
    public static double For(bool upgraded, int startingTier) =>
        (upgraded ? UpgradedPriceMarkup : 1.0) * TierMarkup(startingTier);

    private static double TierMarkup(int startingTier) => startingTier switch
    {
        PromotionTiers.Base => 1.0,
        PromotionTiers.Veteran => VeteranPriceMarkup,
        PromotionTiers.Apex => ApexPriceMarkup,
        _ => throw new ArgumentOutOfRangeException(
            nameof(startingTier),
            startingTier,
            $"Starting tier must be between {PromotionTiers.Base} and {PromotionTiers.Apex}.")
    };
}
