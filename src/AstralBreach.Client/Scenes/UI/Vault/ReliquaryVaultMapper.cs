using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// Turns the run's open vault into what the reliquary vault shows: the gear module, relic and salvage cache the vault
/// offers, each worded from the catalog, and the cache's wording from the deck it would upgrade.
/// </summary>
internal static class ReliquaryVaultMapper
{
    /// <summary>What the reliquary vault shows of <paramref name="run"/>'s open vault.</summary>
    /// <exception cref="InvalidOperationException">The run has no open vault.</exception>
    /// <exception cref="KeyNotFoundException">The vault offers a gear module or a relic the catalog lacks.</exception>
    public static ReliquaryVaultModel Map(RunSnapshot run, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(catalog);
        VaultCacheSnapshot vault = run.PhaseState.Stops.ActiveVault ?? throw new InvalidOperationException(
            $"The reliquary vault needs an open vault, but the run is in {run.Phase}.");

        return new ReliquaryVaultModel(
            vault.OfferedItemId is ItemDefId itemId ? Gear(catalog.GetItem(itemId)) : null,
            vault.OfferedRelicId is RelicDefId relicId ? Relic(relicId, catalog) : null,
            Cache(vault.SalvageOffer, run.Inventory.Deck));
    }

    /// <summary>The column of the gear module <paramref name="item"/>.</summary>
    public static VaultGearModel Gear(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new VaultGearModel(GearCardHeadingMapper.For(item), item.Description);
    }

    /// <summary>The column of the relic offered as <paramref name="relicId"/>.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the relic.</exception>
    public static VaultRelicModel Relic(RelicDefId relicId, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        RelicDefinition relic = catalog.GetRelic(relicId);
        return new VaultRelicModel(
            relic.Rarity,
            BadgeText.For(relic.Rarity),
            relic.Name,
            relic.Description,
            relic.ArtKind ?? throw new InvalidOperationException($"Relic '{relic.Id.Value}' has no art kind."));
    }

    /// <summary>The column of a cache adding <paramref name="salvage"/> Salvage and upgrading a card of <paramref name="deck"/>.</summary>
    public static VaultCacheModel Cache(int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        new(SalvageCacheText.Eyebrow(deck), SalvageCacheText.Headline(salvage, deck), SalvageCacheText.Description(salvage, deck));
}
