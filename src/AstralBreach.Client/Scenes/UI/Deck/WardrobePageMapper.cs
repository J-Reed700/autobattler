using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the Hero cosmetics to the commander's wardrobe tab.</summary>
internal static class WardrobePageMapper
{
    /// <summary>The wardrobe of the commander <paramref name="source"/>'s run leads: what it wears, and each slot's shelf.</summary>
    /// <exception cref="KeyNotFoundException">The commander wears a cosmetic the catalog lacks.</exception>
    public static WardrobePageModel Map(DeckViewerSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        CommanderDefinition commander = source.Run.Commander.Definition;
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn = source.Cosmetics.EquippedFor(commander.Id);
        CosmeticSlot[] slots = Enum.GetValues<CosmeticSlot>();
        return new WardrobePageModel(
            commander.Id,
            $"{commander.Name.ToUpperInvariant()} — HERO COSMETIC WARDROBE",
            [.. slots.Select(slot => Worn(slot, worn, source.Catalog))],
            [.. slots.Select(slot => Shelf(slot, worn, source))]);
    }

    // An empty slot reads NONE.
    private static WornCellModel Worn(CosmeticSlot slot, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn, IContentCatalog catalog) =>
        worn.TryGetValue(slot, out CosmeticDefId id)
            ? new WornCellModel(BadgeText.For(slot), catalog.GetCosmetic(id).Name, IsWorn: true)
            : new WornCellModel(BadgeText.For(slot), "NONE", IsWorn: false);

    private static WardrobeShelfModel Shelf(CosmeticSlot slot, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn, DeckViewerSource source)
    {
        HeroCosmeticsSnapshot owned = source.Cosmetics;
        IReadOnlyList<HeroCosmeticDefinition> shelf = WardrobeShelf.InSlot(source.Catalog.Cosmetics.Values, owned, slot);
        CosmeticDefId? wornId = worn.TryGetValue(slot, out CosmeticDefId id) ? id : null;
        int unlocked = shelf.Count(cosmetic => owned.IsUnlocked(cosmetic.Id));
        return new WardrobeShelfModel(
            string.Create(CultureInfo.InvariantCulture, $"{BadgeText.For(slot)} SLOT ({unlocked}/{shelf.Count} UNLOCKED)"),
            [.. shelf.Select(cosmetic => Trophy(cosmetic, WardrobeShelf.Wear(cosmetic, owned, wornId)))]);
    }

    private static WardrobeTrophyModel Trophy(HeroCosmeticDefinition cosmetic, WardrobeWear wear) => new(
        cosmetic.Slot,
        WardrobeShelf.Request(cosmetic, wear),
        cosmetic.Look.PrimaryColorHex,
        cosmetic.Rarity,
        $"{cosmetic.Name}  [{BadgeText.For(cosmetic.Rarity)}]",
        wear == WardrobeWear.Locked ? $"LOCKED — {cosmetic.SourceHint}" : cosmetic.Description,
        wear);
}
