namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The salvage cache the vault offers, as its column shows it.</summary>
/// <param name="Headline">What the cache grants, e.g. "+40 ◈ SALVAGE + UPGRADE 1 RANDOM CARD".</param>
/// <param name="Description">What claiming the cache does.</param>
internal sealed record VaultCacheModel(string Headline, string Description);
