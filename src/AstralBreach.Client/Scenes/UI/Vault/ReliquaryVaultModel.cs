namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// What the reliquary vault shows: its three mutually exclusive spoils. The gear and relic columns are open with their
/// spoil or closed when the vault holds none; every vault offers its salvage cache.
/// </summary>
/// <param name="Gear">The gear module the vault offers; null when it offers none.</param>
/// <param name="Relic">The relic the vault offers; null when it offers none.</param>
/// <param name="Cache">The salvage cache the vault offers.</param>
internal sealed record ReliquaryVaultModel(
    VaultGearModel? Gear,
    VaultRelicModel? Relic,
    VaultCacheModel Cache);
