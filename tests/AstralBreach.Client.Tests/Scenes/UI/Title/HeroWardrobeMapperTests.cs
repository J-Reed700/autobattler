using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class HeroWardrobeMapperTests
{
    private const string LaurelName = "Victor's Telemetry Laurel · UNCOMMON";
    private const string HaloName = "Scrapyard Welded Halo · UNCOMMON";

    private static readonly CommanderDefId Kaelen = new("kaelen");
    private static readonly CosmeticDefId Laurel = new("cos_crown_breach_laurel");
    private static readonly CosmeticDefId Halo = new("cos_crown_scrapyard_halo");
    private static readonly CosmeticDefId Shards = new("cos_aura_hex_shards");

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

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
            "Customizing Kaelen, The Reef Symbiont — 0/4 slots equipped, 0/24 trophies unlocked (Battle Drops & Mastery).",
            HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, Kaelen).Subtitle);
        Assert.Equal(
            "Customizing Kaelen, The Reef Symbiont — 1/4 slots equipped, 3/24 trophies unlocked (Battle Drops & Mastery).",
            HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen).Subtitle);
    }

    [Fact]
    public void ACommanderTheCatalogLacksIsRefused()
    {
        Assert.Throws<KeyNotFoundException>(
            () => HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, new CommanderDefId("nobody")));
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
            crowns.Cosmetics.Select(cosmetic => cosmetic.Copy.Title));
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
        HeroCosmeticDefinition def = _catalog.GetCosmetic(Laurel);
        CosmeticCardModel laurel = Find(HeroWardrobeMapper.Map(_catalog, Owned(), Kaelen), LaurelName);

        Assert.Equal(
            new CosmeticCardModel(
                Laurel,
                Request: null,
                new CosmeticCardLook(
                    CosmeticSlot.Crown,
                    def.Look.Style,
                    CosmeticColor.Primary(def),
                    CosmeticColor.Secondary(def),
                    CosmeticRarity.Uncommon,
                    def.Acquisition.SetId),
                new CosmeticCardCopy(
                    LaurelName,
                    "CITADEL COMMAND",
                    "Hardlight command chevrons braided into an arched officer's wreath. Pure brass parade swagger."),
                WardrobeWear.Worn,
                IsNew: false),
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
        CosmeticCardModel crown = Find(HeroWardrobeMapper.Map(_catalog, HeroCosmeticsSnapshot.Empty, Kaelen), "Singularity Crown · MYTHIC");

        Assert.Equal(WardrobeWear.Locked, crown.Wear);
        Assert.Equal("LOCKED — Clear Breach Depth 5+", crown.Copy.Description);
    }

    [Fact]
    public void WhatAnotherCommanderWearsIsOnlyOwnedForThisOne()
    {
        CosmeticCardModel laurel = Find(HeroWardrobeMapper.Map(_catalog, Owned(), new CommanderDefId("selene")), LaurelName);

        Assert.Equal((Laurel, WardrobeWear.Owned), (laurel.Request, laurel.Wear));
    }

    // Three trophies unlocked, and Kaelen wearing the laurel.
    private static HeroCosmeticsSnapshot Owned() => new(
        new HashSet<CosmeticDefId> { Laurel, Halo, Shards },
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
        {
            [Kaelen] = new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = Laurel },
        },
        FrozenDictionary<CommanderDefId, ActiveCosmeticSetSnapshot>.Empty);

    private static CosmeticCardModel Find(HeroWardrobeModel wardrobe, string name) =>
        wardrobe.Slots.SelectMany(slot => slot.Cosmetics).Single(candidate => candidate.Copy.Title == name);
}
