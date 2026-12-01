namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// What the reliquary vault shows: its three mutually exclusive spoils, each column open with its spoil or closed when
/// the vault holds none.
/// </summary>
/// <param name="Gear">The gear module the vault offers; null when it offers none.</param>
/// <param name="Relic">The relic the vault offers; null when it offers none.</param>
/// <param name="CacheEyebrow">The label over the salvage cache's column, open or closed.</param>
/// <param name="Cache">The salvage cache the vault offers; null when no vault is open.</param>
internal sealed record ReliquaryVaultModel(
    VaultGearModel? Gear,
    VaultRelicModel? Relic,
    string CacheEyebrow,
    VaultCacheModel? Cache);
