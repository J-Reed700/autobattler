using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The vault's salvage cache, worded from the deck. The cache always adds its Salvage and upgrades one random card that
/// can still take its upgrade, so once no card can it offers the Salvage alone.
/// </summary>
public static class SalvageCacheText
{
    /// <summary>The label over the vault's cache column: "SALVAGE &amp; CALIBRATION", or "SALVAGE" alone.</summary>
    public static string Eyebrow(IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.AnyCardCanTakeOne(deck) ? "SALVAGE & CALIBRATION" : "SALVAGE";

    /// <summary>The cache as the map's vault preview names it: "Heavy Salvage Cache + Card Upgrade", or without the upgrade.</summary>
    public static string MapPreviewName(IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.AnyCardCanTakeOne(deck) ? "Heavy Salvage Cache + Card Upgrade" : "Heavy Salvage Cache";

    /// <summary>The cache's headline, e.g. "+40 ◈ SALVAGE + UPGRADE 1 RANDOM CARD".</summary>
    public static string Headline(int salvage, IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.AnyCardCanTakeOne(deck)
            ? $"{SalvageAmountText.Delta(salvage)} SALVAGE + UPGRADE 1 RANDOM CARD"
            : $"{SalvageAmountText.Delta(salvage)} SALVAGE";

    /// <summary>What claiming the cache does, with the cost changes the upgrade could make.</summary>
    public static string Description(int salvage, IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.CostChanges(deck) is { } changes
            ? string.Create(CultureInfo.InvariantCulture, $"Inject +{salvage} Salvage into your operational reserves and calibrate 1 random unupgraded schematic in your deck ({changes}).")
            : string.Create(CultureInfo.InvariantCulture, $"Inject +{salvage} Salvage into your operational reserves. Every schematic in your deck is already upgraded.");
}
