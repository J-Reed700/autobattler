using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>Shared card-play ordering for smoke tests and room goldens.</summary>
internal static class DiagnosticCardPlayOrder
{
    /// <summary>Orders <paramref name="cards"/>: free orders, units/banners, augments, then other orders; rarer and pricier first.</summary>
    public static IEnumerable<CardSnapshot> Sort(IEnumerable<CardSnapshot> cards) =>
        cards
            .OrderBy(Priority)
            .ThenByDescending(static card => RarityRank(card.Profile.Rarity))
            .ThenByDescending(static card => card.Cost.Energy.EffectiveCost);

    // Free orders first (they tend to grant energy, stars or cards), then units, whose bodies carry the clash, then
    // augments for those units, then everything else.
    private static int Priority(CardSnapshot card) => card.Profile.CardType switch
    {
        CardType.Order when card.Cost.Energy.EffectiveCost == 0 && !card.Cost.Energy.IsXCost => 0,
        CardType.Unit or CardType.Banner => 1,
        CardType.Augment => 2,
        CardType.Order => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.CardType, "Unsupported card type.")
    };

    private static int RarityRank(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => 0,
        CardRarity.Common => 1,
        CardRarity.Rare => 2,
        CardRarity.Heroic => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unsupported card rarity.")
    };
}
