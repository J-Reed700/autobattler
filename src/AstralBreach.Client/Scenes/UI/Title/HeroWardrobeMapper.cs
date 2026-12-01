using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// Turns the player's cosmetics into the hero wardrobe: its button's tally, and a shelf for each slot (in the
/// <see cref="WardrobeShelf"/> order) with what the selected commander wears there.
/// </summary>
internal static class HeroWardrobeMapper
{
    /// <summary>What the WARDROBE button reads: the trophies unlocked of all there are, e.g. "WARDROBE (3/20)".</summary>
    public static string ButtonText(IContentCatalog catalog, HeroCosmeticsSnapshot owned)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(owned);
        return $"WARDROBE ({owned.UnlockedIds.Count}/{catalog.Cosmetics.Count})";
    }

    /// <summary>
    /// What the wardrobe shows <paramref name="commander"/> of <paramref name="owned"/>. A commander the catalog lacks
    /// is named by their id.
    /// </summary>
    public static HeroWardrobeModel Map(IContentCatalog catalog, HeroCosmeticsSnapshot owned, CommanderDefId commander)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(owned);
        string name = catalog.Commanders.TryGetValue(commander, out CommanderDefinition? definition)
            ? definition.Name
            : commander.Value;
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = owned.EquippedFor(commander);
        CosmeticSlot[] slots = Enum.GetValues<CosmeticSlot>();
        return new HeroWardrobeModel(
            $"Customizing {name} — {equipped.Count}/{slots.Length} slots equipped, {owned.UnlockedIds.Count}/{catalog.Cosmetics.Count} trophies unlocked (Elite & Boss bonus drops).",
            [.. slots.Select(slot => Shelf(slot, catalog, owned, equipped))]);
    }

    private static WardrobeSlotModel Shelf(
        CosmeticSlot slot, IContentCatalog catalog, HeroCosmeticsSnapshot owned, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped)
    {
        // An empty slot is a real state: the commander wears nothing there.
        CosmeticDefId? worn = equipped.TryGetValue(slot, out CosmeticDefId wornId) ? wornId : null;
        return new WardrobeSlotModel(
            $"{BadgeText.For(slot)} SLOT",
            [.. WardrobeShelf.InSlot(catalog.Cosmetics.Values, owned, slot).Select(cosmetic => Cosmetic(cosmetic, owned, worn))]);
    }

    private static WardrobeCosmeticModel Cosmetic(HeroCosmeticDefinition cosmetic, HeroCosmeticsSnapshot owned, CosmeticDefId? worn)
    {
        WardrobeWear wear = WardrobeShelf.Wear(cosmetic, owned, worn);
        return new WardrobeCosmeticModel(
            cosmetic.Slot,
            WardrobeShelf.Request(cosmetic, wear),
            wear,
            $"{cosmetic.Name} · {BadgeText.For(cosmetic.Rarity)}",
            wear == WardrobeWear.Locked ? $"LOCKED — {cosmetic.SourceHint}" : cosmetic.Description,
            cosmetic.Look.PrimaryColorHex,
            cosmetic.Rarity);
    }
}
