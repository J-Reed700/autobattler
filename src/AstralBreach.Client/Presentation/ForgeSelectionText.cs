namespace AstralBreach.Client.Presentation;

/// <summary>
/// The forge's picks worded: each choice's SELECT button, and what the upgrade and enchant tabs' confirm bars say is
/// ready, or still missing.
/// </summary>
public static class ForgeSelectionText
{
    /// <summary>What the upgrade tab's confirm bar says until a card is picked.</summary>
    public const string UpgradeWaiting = "Select an unupgraded schematic to upgrade.";

    /// <summary>What the enchant tab's confirm bar says until a card and an enchantment are both picked.</summary>
    public const string EnchantWaiting = "Select both a Unit/Banner card and a Forge Enchantment.";

    /// <summary>The name the enchant tab's confirm bar gives a picked card it can't find in the deck.</summary>
    public const string UnknownCard = "Card";

    /// <summary>A choice's SELECT button, which reads selected while its choice is the one picked.</summary>
    public static string Pick(bool picked) => picked ? "SELECTED ✓" : "SELECT";

    /// <summary>The upgrade tab's confirm bar once a card is picked, e.g. "Ready: Upgrade [Railgunner] (-1 ⚡).".</summary>
    public static string UpgradeReady(string cardName, string costChange) => $"Ready: Upgrade [{cardName}] ({costChange}).";

    /// <summary>The enchant tab's confirm bar once both are picked, e.g. "Ready: Bind [Bastion] onto [Railgunner].".</summary>
    public static string EnchantReady(string enchantmentName, string cardName) => $"Ready: Bind [{enchantmentName}] onto [{cardName}].";
}
