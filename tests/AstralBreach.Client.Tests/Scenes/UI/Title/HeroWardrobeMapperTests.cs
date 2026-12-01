using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class HeroWardrobeMapperTests
{
    private const string LaurelName = "Victor's Telemetry Laurel · UNCOMMON";
    private const string HaloName = "Scrapyard Welded Halo · UNCOMMON";

    private static readonly CommanderDefId Kaelen = new("kaelen");
    private static readonly CosmeticDefId Laurel = new("cos_crown_breach_laurel");
    private static readonly CosmeticDefId Halo = new("cos_crown_scrapyard_halo");
    private static readonly CosmeticDefId Shards = new("cos_aura_hex_shards");

    private readonly IContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void TheButtonTalliesTheTrophiesUnlocked()
    {
        Assert.Equal("WARDROBE (0/24)", HeroWardrobeMapper.ButtonText(_catalog, HeroCosmeticsSnapshot.Empty));
        Assert.Equal("WARDROBE (3/24)", HeroWardrobeMapper.ButtonText(_catalog, Owned()));
    }

    [Fact]
    public void TheSubtitleNamesWhoIsBeingDressedAndTalliesTheirSlotsAndTheTrophies()
    {
        Assert.Equal(
            "Customizing Kaelen, The Reef Symbiont — 0/4 slots equipped, 0/24 trophies unlocked (Elite & Boss bonus drops).",
            HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, Kaelen).Subtitle);
        Assert.Equal(
            "Customizing Kaelen, The Reef Symbiont — 1/4 slots equipped, 3/24 trophies unlocked (Elite & Boss bonus drops).",
            HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen).Subtitle);
    }

    [Fact]
    public void ACommanderTheCatalogLacksIsNamedByTheirId()
    {
        Assert.Equal(
            "Customizing nobody — 0/4 slots equipped, 0/24 trophies unlocked (Elite & Boss bonus drops).",
            HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, new CommanderDefId("nobody")).Subtitle);
    }

    [Fact]
    public void ThereIsAShelfForEachSlotInTheSlotsOrder()
    {
        HeroWardrobeModel wardrobe = HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen);

        Assert.Equal(["CROWN SLOT", "AURA SLOT", "FRAME SLOT", "MANTLE SLOT"], wardrobe.Slots.Select(slot => slot.Heading));
        Assert.All(wardrobe.Slots, slot => Assert.Equal(6, slot.Cosmetics.Count));
    }

    [Fact]
    public void AShelfShowsTheUnlockedFirstThenTheRarerAndMarksWhatIsWorn()
    {
        WardrobeSlotModel crowns = HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen).Slots[0];

        Assert.Equal(
            [
                HaloName,
                LaurelName,
                "Singularity Crown · MYTHIC",
                "Starlight Anvil Crest · RARE",
                "Twin-Phase Crescent Horns · RARE",
                "Void-Glass Tri-Spire · RARE",
            ],
            crowns.Cosmetics.Select(cosmetic => cosmetic.Name));
        Assert.Equal(
            [
                WardrobeWear.Owned,
                WardrobeWear.Worn,
                WardrobeWear.Locked,
                WardrobeWear.Locked,
                WardrobeWear.Locked,
                WardrobeWear.Locked,
            ],
            crowns.Cosmetics.Select(cosmetic => cosmetic.Wear));
    }

    [Fact]
    public void AWornCosmeticReadsItsNameItsRarityAndWhatItIs()
    {
        WardrobeCosmeticModel laurel = Find(HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen), LaurelName);

        Assert.Equal(
            new WardrobeCosmeticModel(
                CosmeticSlot.Crown,
                Request: null,
                WardrobeWear.Worn,
                LaurelName,
                "Hardlight command chevrons braided into an arched officer's wreath. Pure brass parade swagger.",
                "#E3B857",
                CosmeticRarity.Uncommon),
            laurel);
    }

    [Fact]
    public void AnOwnedCosmeticsButtonPutsItOnAndTheWornOnesEmptiesItsSlot()
    {
        HeroWardrobeModel wardrobe = HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen);

        Assert.Equal(Halo, Find(wardrobe, HaloName).Request);
        Assert.Null(Find(wardrobe, LaurelName).Request);
    }

    [Fact]
    public void ALockedCosmeticSaysWhereItDrops()
    {
        WardrobeCosmeticModel crown = Find(HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, Kaelen), "Singularity Crown · MYTHIC");

        Assert.Equal(WardrobeWear.Locked, crown.Wear);
        Assert.Equal("LOCKED — Act Boss Trophy Drop", crown.Text);
    }

    [Fact]
    public void WhatAnotherCommanderWearsIsOnlyOwnedForThisOne()
    {
        WardrobeCosmeticModel laurel = Find(HeroWardrobeMapper.Map(_catalog, Owned(), new CommanderDefId("selene")), LaurelName);

        Assert.Equal((Laurel, WardrobeWear.Owned), (laurel.Request, laurel.Wear));
    }

    // Three trophies unlocked, and Kaelen wearing the laurel.
    private static HeroCosmeticsSnapshot Owned() => new(
        new HashSet<CosmeticDefId> { Laurel, Halo, Shards },
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
        {
            [Kaelen] = new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = Laurel },
        });

    private static WardrobeCosmeticModel Find(HeroWardrobeModel wardrobe, string name) =>
        wardrobe.Slots.SelectMany(slot => slot.Cosmetics).Single(candidate => candidate.Name == name);
}
