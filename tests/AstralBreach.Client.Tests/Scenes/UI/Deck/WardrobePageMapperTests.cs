using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class WardrobePageMapperTests
{
    private static readonly CosmeticDefId ScrapyardHalo = new("cos_crown_scrapyard_halo");
    private static readonly CosmeticDefId SingularityCrown = new("cos_crown_singularity_ring");
    private static readonly CosmeticDefId HexShards = new("cos_aura_hex_shards");

    private readonly DeckSamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void TheWardrobeIsTheCommandersWithWhatItWearsInEachSlot()
    {
        WardrobePageModel wardrobe = Map([ScrapyardHalo, HexShards], new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Aura] = HexShards });

        Assert.Equal(_samples.Commander.Id, wardrobe.Commander);
        Assert.Equal($"{_samples.Commander.Name.ToUpperInvariant()} — HERO COSMETIC WARDROBE", wardrobe.Title);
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
            Enum.GetValues<CosmeticSlot>().Select(slot =>
                $"{slot.ToString().ToUpperInvariant()} SLOT ({(slot == CosmeticSlot.Crown ? 2 : slot == CosmeticSlot.Aura ? 1 : 0)}/{_samples.Catalog.Cosmetics.Values.Count(cosmetic => cosmetic.Slot == slot)} UNLOCKED)"),
            wardrobe.Shelves.Select(shelf => shelf.Header));
    }

    [Fact]
    public void AShelfShowsTheUnlockedCosmeticsFirstAndTheRarerBeforeTheCommoner()
    {
        WardrobeShelfModel crowns = Map([ScrapyardHalo, SingularityCrown], new Dictionary<CosmeticSlot, CosmeticDefId>()).Shelves[0];

        Assert.Equal(
            [$"{Name(SingularityCrown)} · MYTHIC", $"{Name(ScrapyardHalo)} · UNCOMMON"],
            crowns.Trophies.Take(2).Select(trophy => trophy.Title));
        Assert.All(crowns.Trophies.Skip(2), trophy => Assert.Equal(WardrobeWear.Locked, trophy.Wear));
    }

    [Fact]
    public void AWornCosmeticsButtonEmptiesItsSlotAndAnOwnedOnesDressesIt()
    {
        WardrobeShelfModel crowns = Map([ScrapyardHalo, SingularityCrown], new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = ScrapyardHalo }).Shelves[0];
        HeroCosmeticDefinition halo = _samples.Catalog.GetCosmetic(ScrapyardHalo);

        Assert.Equal(
            new CosmeticCardModel(CosmeticSlot.Crown, Request: null, halo.Look.PrimaryColorHex, halo.Rarity, $"{halo.Name} · UNCOMMON", halo.Description, WardrobeWear.Worn),
            crowns.Trophies[1]);
        Assert.Equal((SingularityCrown, WardrobeWear.Owned), (crowns.Trophies[0].Request, crowns.Trophies[0].Wear));
    }

    [Fact]
    public void ALockedCosmeticSaysWhereItDrops()
    {
        CosmeticCardModel locked = Map([], new Dictionary<CosmeticSlot, CosmeticDefId>()).Shelves[0].Trophies[0];
        HeroCosmeticDefinition cosmetic = _samples.Catalog.GetCosmetic(locked.Request!.Value);

        Assert.Equal(WardrobeWear.Locked, locked.Wear);
        Assert.Equal($"LOCKED — {cosmetic.SourceHint}", locked.Description);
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
        return WardrobePageMapper.Map(new DeckViewerSource(run, _samples.Catalog, _samples.Cosmetics(unlocked, worn)));
    }

    private string Name(CosmeticDefId cosmetic) => _samples.Catalog.GetCosmetic(cosmetic).Name;
}
