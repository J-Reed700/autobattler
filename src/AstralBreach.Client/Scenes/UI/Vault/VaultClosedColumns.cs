namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>How the vault's gear and relic columns read when they hold no spoil. Every vault offers its salvage cache.</summary>
internal static class VaultClosedColumns
{
    /// <summary>The gear column of a vault that recovered no gear module.</summary>
    public static readonly VaultClosedColumnModel Gear = new(
        "CYBERNETIC GEAR",
        "UNAVAILABLE",
        "UNAVAILABLE",
        "No gear in this vault.",
        "UNAVAILABLE");

    /// <summary>The relic column of a vault whose every relic the commander already holds.</summary>
    public static readonly VaultClosedColumnModel Relic = new(
        "ANCIENT RELIC",
        "DEPLETED",
        "ALL RELICS OWNED",
        "You already own every Relic.",
        "ALL RELICS OWNED");
}
