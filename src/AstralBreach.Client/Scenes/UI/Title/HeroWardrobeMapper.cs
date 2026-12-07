using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// Turns the player's cosmetics into the hero wardrobe: its button's tally, and a shelf for each slot (in the
/// <see cref="WardrobeShelf"/> order) with what the selected commander wears there.
/// </summary>
internal static class HeroWardrobeMapper
{
    /// <summary>What the WARDROBE button reads: the trophies unlocked of all there are, e.g. "WARDROBE (3/24)".</summary>
    public static string ButtonText(IContentCatalog catalog, HeroCosmeticsSnapshot owned) =>
        CosmeticText.WardrobeButtonText(catalog, owned);

    /// <summary>What the wardrobe shows <paramref name="commander"/> of <paramref name="owned"/>.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks <paramref name="commander"/>.</exception>
    public static HeroWardrobeModel Map(IContentCatalog catalog, HeroCosmeticsSnapshot owned, CommanderDefId commander)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(owned);
        string name = catalog.GetCommander(commander).Name;
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = owned.EquippedFor(commander);
        CosmeticSlot[] slots = Enum.GetValues<CosmeticSlot>();
        return new HeroWardrobeModel(
            commander,
            CosmeticText.WardrobeSubtitle(name, equipped.Count, slots.Length, owned.UnlockedIds.Count, catalog.Cosmetics.Count),
            [.. slots.Select(slot => Shelf(slot, catalog, owned, equipped))]);
    }

    private static WardrobeSlotModel Shelf(
        CosmeticSlot slot, IContentCatalog catalog, HeroCosmeticsSnapshot owned, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped)
    {
        // An empty slot is a real state: the commander wears nothing there.
        CosmeticDefId? worn = equipped.TryGetValue(slot, out CosmeticDefId wornId) ? wornId : null;
        return new WardrobeSlotModel(
            CosmeticText.SlotHeading(slot),
            [.. WardrobeShelf.InSlot(catalog.Cosmetics.Values, owned, slot)
                .Select(cosmetic => CosmeticCardMapper.For(cosmetic, WardrobeShelf.Wear(cosmetic, owned, worn)))]);
    }
}
