using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// What an upgrade does to a deck card that can still take one, worded from the upgrade its snapshot carries. Asking
/// about a card that can take none is a caller bug and throws.
/// </summary>
public static class CardUpgradeText
{
    /// <summary>The card's cost now and after its upgrade, e.g. "2 → 1 ⚡".</summary>
    /// <exception cref="ArgumentException">The card can take no upgrade.</exception>
    public static string CostPreview(RunCardSnapshot card)
    {
        CardUpgradeSnapshot upgrade = RequireUpgrade(card);
        return $"{CardCostText.For(card.Cost)} → {CardCostText.For(upgrade.Cost)} ⚡";
    }

    /// <summary>
    /// The change the card's upgrade makes to its cost: "-1 ⚡" off a fixed cost, "X+1 ⚡" onto an X, or
    /// "cost stays 0 ⚡" when it can't go lower.
    /// </summary>
    /// <exception cref="ArgumentException">The card can take no upgrade.</exception>
    public static string CostChange(RunCardSnapshot card)
    {
        CardUpgradeSnapshot upgrade = RequireUpgrade(card);
        return CostChange(card.Cost, upgrade.Cost);
    }

    /// <summary>The card's name after its upgrade, e.g. "Railgunner +1".</summary>
    /// <exception cref="ArgumentException">The card can take no upgrade.</exception>
    public static string UpgradedName(RunCardSnapshot card)
    {
        CardUpgradeSnapshot upgrade = RequireUpgrade(card);
        return CardNameText.WithUpgrade(card.Definition.Name, upgrade.Level);
    }

    /// <summary>Whether any of the deck's cards can still take an upgrade.</summary>
    public static bool AnyCardCanTakeOne(IEnumerable<RunCardSnapshot> deck)
    {
        ArgumentNullException.ThrowIfNull(deck);
        return deck.Any(static card => card.Forge.Upgrade is not null);
    }

    /// <summary>
    /// The changes an upgrade could make to one of the deck's cards that can still take one, e.g. "-1 ⚡ or X+1 ⚡";
    /// null when none can.
    /// </summary>
    public static string? CostChanges(IEnumerable<RunCardSnapshot> deck)
    {
        ArgumentNullException.ThrowIfNull(deck);
        List<string> changes = [.. deck
            .Where(static card => card.Forge.Upgrade is not null)
            .Select(CostChange)
            .Distinct(StringComparer.Ordinal)];
        return changes.Count > 0 ? string.Join(" or ", changes) : null;
    }

    private static CardUpgradeSnapshot RequireUpgrade(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Forge.Upgrade ?? throw new ArgumentException(
            $"{card.Definition.Name} (run card {card.RunCardId}) can take no upgrade.", nameof(card));
    }

    /// <summary>
    /// An upgrade takes an unupgraded card to its one upgrade: an X-cost card gains the X its upgraded cost shows, and
    /// a fixed cost drops by what the upgrade saves, or stays where it can't go lower.
    /// </summary>
    private static string CostChange(EnergyCostSnapshot now, EnergyCostSnapshot upgraded)
    {
        if (upgraded.IsXCost)
        {
            return $"{CardCostText.For(upgraded)} ⚡";
        }

        int saved = now.EffectiveCost - upgraded.EffectiveCost;
        return saved > 0
            ? string.Create(CultureInfo.InvariantCulture, $"-{saved} ⚡")
            : $"cost stays {CardCostText.For(upgraded)} ⚡";
    }
}
