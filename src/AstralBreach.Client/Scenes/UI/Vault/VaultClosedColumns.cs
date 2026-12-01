namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>How each of the vault's columns reads when it holds no spoil.</summary>
internal static class VaultClosedColumns
{
    /// <summary>The gear column of a vault that recovered no gear module.</summary>
    public static readonly VaultClosedColumnModel Gear = new(
        "CYBERNETIC GEAR",
        "UNAVAILABLE",
        "UNAVAILABLE",
        "No Cybernetic Gear module was recovered in this vault chamber.",
        "UNAVAILABLE");

    /// <summary>The relic column of a vault whose every relic the commander already holds.</summary>
    public static readonly VaultClosedColumnModel Relic = new(
        "ANCIENT RELIC",
        "DEPLETED",
        "ALL RELICS OWNED",
        "All recoverable Astral Relics in this sector are already bound to your Commander.",
        "ALL RELICS OWNED");

    /// <summary>The cache column while no vault is open, under <paramref name="eyebrow"/>.</summary>
    public static VaultClosedColumnModel Cache(string eyebrow) => new(
        eyebrow,
        "UNAVAILABLE",
        "VAULT SEALED",
        "No active Reliquary Cache is currently unlocked.",
        "UNAVAILABLE");
}
