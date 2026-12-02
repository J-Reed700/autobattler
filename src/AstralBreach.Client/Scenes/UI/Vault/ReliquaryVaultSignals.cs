namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>What the reliquary vault tells its screen, as the screen's public events do.</summary>
/// <param name="ClaimItem">The player pressed CLAIM GEAR.</param>
/// <param name="ClaimRelic">The player pressed CLAIM RELIC.</param>
/// <param name="ClaimSalvageCache">The player pressed EXTRACT CACHE.</param>
internal sealed record ReliquaryVaultSignals(Action ClaimItem, Action ClaimRelic, Action ClaimSalvageCache);
