using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class WardrobePageMapperTests
{
    private static readonly CosmeticDefId ScrapyardHalo = new("cos_crown_scrapyard_halo");
    private static readonly CosmeticDefId SingularityCrown = new("cos_crown_singularity_ring");
    private static readonly CosmeticDefId HexShards = new("cos_aura_hex_shards");

    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void TheWardrobeIsTheCommandersWithWhatItWearsInEachSlot()
    {
        WardrobePageModel wardrobe = Map([ScrapyardHalo, HexShards], new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Aura] = HexShards });

        Assert.Equal(_samples.Commander.Id, wardrobe.Commander);
        Assert.Equal("VAELIS, THE AEGIS-CONDUIT — HERO COSMETIC WARDROBE", wardrobe.Title);
        Assert.Equal(
            [
                new WornCellModel("CROWN", "NONE", IsWorn: false),
                new WornCellModel("AURA", Name(HexShards), IsWorn: true),
                new WornCellModel("FRAME", "NONE", IsWorn: false),
                new WornCellModel("MANTLE", "NONE", IsWorn: false)
            ],
            wardrobe.Worn);
    }

    [Fact]
    public void EachSlotHasAShelfCountingItsUnlockedCosmetics()
    {
        WardrobePageModel wardrobe = Map([ScrapyardHalo, SingularityCrown, HexShards], new Dictionary<CosmeticSlot, CosmeticDefId>());

        Assert.Equal(
            [
                "CROWN SLOT (2/6 UNLOCKED)",
                "AURA SLOT (1/6 UNLOCKED)",
                "FRAME SLOT (0/6 UNLOCKED)",
                "MANTLE SLOT (0/6 UNLOCKED)"
            ],
            wardrobe.Shelves.Select(shelf => shelf.Header));
    }

    [Fact]
    public void AShelfShowsTheUnlockedCosmeticsFirstAndTheRarerBeforeTheCommoner()
    {
        WardrobeShelfModel crowns = Map([ScrapyardHalo, SingularityCrown], new Dictionary<CosmeticSlot, CosmeticDefId>()).Shelves[0];

        Assert.Equal(
            [$"{Name(SingularityCrown)} · MYTHIC", $"{Name(ScrapyardHalo)} · UNCOMMON"],
            crowns.Trophies.Take(2).Select(trophy => trophy.Copy.Title));
        Assert.All(crowns.Trophies.Skip(2), trophy => Assert.Equal(WardrobeWear.Locked, trophy.Wear));
    }

    [Fact]
    public void AWornCosmeticsButtonEmptiesItsSlotAndAnOwnedOnesDressesIt()
    {
        WardrobeShelfModel crowns = Map([ScrapyardHalo, SingularityCrown], new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = ScrapyardHalo }).Shelves[0];
        HeroCosmeticDefinition halo = _samples.Catalog.GetCosmetic(ScrapyardHalo);

        Assert.Equal(
            new CosmeticCardModel(
                ScrapyardHalo,
                Request: null,
                new CosmeticCardLook(
                    CosmeticSlot.Crown,
                    halo.Look.Style,
                    CosmeticColor.Primary(halo),
                    CosmeticColor.Secondary(halo),
                    halo.Rarity,
                    halo.Acquisition.SetId),
                new CosmeticCardCopy($"{halo.Name} · UNCOMMON", "MACH VANGUARD", halo.Description),
                WardrobeWear.Worn,
                IsNew: false),
            crowns.Trophies[1]);
        Assert.Equal((SingularityCrown, WardrobeWear.Owned), (crowns.Trophies[0].Request, crowns.Trophies[0].Wear));
    }

    [Fact]
    public void ALockedCosmeticSaysWhereItDrops()
    {
        CosmeticCardModel locked = Map([], new Dictionary<CosmeticSlot, CosmeticDefId>()).Shelves[0].Trophies[0];

        Assert.Equal(WardrobeWear.Locked, locked.Wear);
        Assert.StartsWith("LOCKED — ", locked.Copy.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void AWornCosmeticTheCatalogLacksStopsTheWardrobe()
    {
        var missing = new CosmeticDefId("cos_not_in_the_catalog");

        Assert.Throws<KeyNotFoundException>(() => Map([missing], new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Mantle] = missing }));
    }

    private WardrobePageModel Map(IEnumerable<CosmeticDefId> unlocked, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> worn)
    {
        RunSnapshot run = _samples.Run(Inventory([], [], []));
        return WardrobePageMapper.Map(new DeckViewerSource(run, _samples.Catalog, _samples.Cosmetics(unlocked, worn)), static _ => false);
    }

    private string Name(CosmeticDefId cosmetic) => _samples.Catalog.GetCosmetic(cosmetic).Name;
}
