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

    private static WornCellModel Worn(CosmeticSlot slot, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn, IContentCatalog catalog)
    {
        string? name = worn.TryGetValue(slot, out CosmeticDefId id) && catalog.Cosmetics.TryGetValue(id, out HeroCosmeticDefinition? cosmetic)
            ? cosmetic.Name
            : null;
        return new WornCellModel(BadgeText.For(slot), name ?? "NONE", IsWorn: name is not null);
    }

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
