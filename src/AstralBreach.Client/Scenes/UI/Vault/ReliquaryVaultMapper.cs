using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// Turns the run's open vault and its deck into what the reliquary vault shows: the gear module, relic and salvage cache
/// the vault offers, each worded from the catalog, and the cache's wording from the deck it would upgrade.
/// </summary>
internal static class ReliquaryVaultMapper
{
    /// <summary>What the reliquary vault shows of <paramref name="vault"/>, if one is open, for <paramref name="deck"/>.</summary>
    /// <exception cref="KeyNotFoundException">The vault offers a gear module the catalog lacks.</exception>
    public static ReliquaryVaultModel Map(VaultCacheSnapshot? vault, IReadOnlyList<RunCardSnapshot> deck, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(deck);
        ArgumentNullException.ThrowIfNull(catalog);
        return new ReliquaryVaultModel(
            vault?.OfferedItemId is ItemDefId itemId ? Gear(catalog.GetItem(itemId)) : null,
            vault?.OfferedRelicId is RelicDefId relicId ? Relic(relicId, catalog) : null,
            SalvageCacheText.Eyebrow(deck),
            vault is null ? null : Cache(vault.SalvageOffer, deck));
    }

    /// <summary>The column of the gear module <paramref name="item"/>.</summary>
    public static VaultGearModel Gear(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new VaultGearModel(GearCardHeadingMapper.For(item), item.Description);
    }

    /// <summary>The column of the relic offered as <paramref name="relicId"/>.</summary>
    public static VaultRelicModel Relic(RelicDefId relicId, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        RelicDefinition? relic = catalog.Relics.TryGetValue(relicId, out RelicDefinition? found) ? found : null;
        RelicRarity rarity = relic?.Rarity ?? RelicRarity.Common;
        string name = relic?.Name ?? relicId.Value;
        string description = relic?.Description ?? "Ancient pre-Breach artifact granting a persistent tactical effect.";
        return new VaultRelicModel(rarity, BadgeText.For(rarity), name, description, CardArtResolver.ResolveRelicKey(name, description));
    }

    /// <summary>The column of a cache adding <paramref name="salvage"/> Salvage and upgrading a card of <paramref name="deck"/>.</summary>
    public static VaultCacheModel Cache(int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        new(SalvageCacheText.Headline(salvage, deck), SalvageCacheText.Description(salvage, deck));
}
