using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the Hero cosmetics to the commander's wardrobe tab.</summary>
internal static class WardrobePageMapper
{
    /// <summary>The wardrobe of the commander <paramref name="source"/>'s run leads: what it wears, and each slot's shelf.</summary>
    /// <exception cref="KeyNotFoundException">The commander wears a cosmetic the catalog lacks.</exception>
    public static WardrobePageModel Map(DeckViewerSource source) => Map(source, static _ => false);

    /// <summary>Maps the wardrobe with <paramref name="isNew"/> marking newly unlocked cosmetics from the current run.</summary>
    public static WardrobePageModel Map(DeckViewerSource source, Func<CosmeticDefId, bool> isNew)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(isNew);
        CommanderDefinition commander = source.Run.Commander.Definition;
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn = source.Cosmetics.EquippedFor(commander.Id);
        CosmeticSlot[] slots = Enum.GetValues<CosmeticSlot>();
        WardrobeShelfModel[] shelves = [.. slots.Select(slot => Shelf(slot, worn, source, isNew))];
        bool hasNew = shelves.Any(shelf => shelf.Trophies.Any(trophy => trophy.IsNew));
        return new WardrobePageModel(
            commander.Id,
            $"{commander.Name.ToUpperInvariant()} — HERO COSMETIC WARDROBE",
            hasNew,
            [.. slots.Select(slot => Worn(slot, worn, source.Catalog))],
            shelves);
    }

    // An empty slot reads NONE.
    private static WornCellModel Worn(CosmeticSlot slot, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn, IContentCatalog catalog) =>
        worn.TryGetValue(slot, out CosmeticDefId id)
            ? new WornCellModel(BadgeText.For(slot), catalog.GetCosmetic(id).Name, IsWorn: true)
            : new WornCellModel(BadgeText.For(slot), "NONE", IsWorn: false);

    private static WardrobeShelfModel Shelf(
        CosmeticSlot slot,
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn,
        DeckViewerSource source,
        Func<CosmeticDefId, bool> isNew)
    {
        HeroCosmeticsSnapshot owned = source.Cosmetics;
        IReadOnlyList<HeroCosmeticDefinition> shelf = WardrobeShelf.InSlot(source.Catalog.Cosmetics.Values, owned, slot);
        CosmeticDefId? wornId = worn.TryGetValue(slot, out CosmeticDefId id) ? id : null;
        int unlocked = shelf.Count(cosmetic => owned.IsUnlocked(cosmetic.Id));
        return new WardrobeShelfModel(
            CosmeticText.SlotTallyHeading(slot, unlocked, shelf.Count),
            [.. shelf.Select(cosmetic => CosmeticCardMapper.For(cosmetic, WardrobeShelf.Wear(cosmetic, owned, wornId), isNew(cosmetic.Id)))]);
    }
}
