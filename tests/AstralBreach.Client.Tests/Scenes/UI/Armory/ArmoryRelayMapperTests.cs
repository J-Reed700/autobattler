using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Armory;

public sealed class ArmoryRelayMapperTests
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void EveryOfferIsShownInTheArmorysOrderWithTheDecksSize()
    {
        var armory = new ArmoryRelaySnapshot(
            [_samples.Injector.Id, _samples.Fang.Id],
            [Offer(_samples.RareOrder, 0), Offer(_samples.Banner, 1), Offer(_samples.Unit, 0)]);
        RunInventorySnapshot inventory = Inventory([_samples.Catalog.DeckCard(4, _samples.Banner), _samples.Catalog.DeckCard(9, _samples.Unit)]);

        ArmoryRelayModel model = ArmoryRelayMapper.Map(inventory, armory, _samples.Catalog);

        Assert.Equal("2", model.DeckCount);
        Assert.Equal([_samples.Injector.Id, _samples.Fang.Id], model.Gear.Select(gear => gear.Id));
        Assert.Equal([_samples.RareOrder.Id, _samples.Banner.Id, _samples.Unit.Id], model.Requisitions.Select(offer => offer.Id));
        Assert.Equal([4, 9], model.Replicate.Deck.Select(card => card.RunCardId));
        Assert.True(model.Replicate.Enabled);
    }

    [Fact]
    public void WithoutAnArmoryNothingIsOfferedAndTheDeckCannotBeReplicated()
    {
        ArmoryRelayModel model = ArmoryRelayMapper.Map(Inventory([_samples.Catalog.DeckCard(4, _samples.Banner)]), armory: null, _samples.Catalog);

        Assert.Empty(model.Gear);
        Assert.Empty(model.Requisitions);
        Assert.Equal([4], model.Replicate.Deck.Select(card => card.RunCardId));
        Assert.False(model.Replicate.Enabled);
    }

    [Fact]
    public void AnEmptyDeckIsCountedAsNone()
    {
        ArmoryRelayModel model = ArmoryRelayMapper.Map(Inventory([]), new ArmoryRelaySnapshot([], []), _samples.Catalog);

        Assert.Equal("0", model.DeckCount);
        Assert.Empty(model.Replicate.Deck);
    }

    [Fact]
    public void AGearModuleTheCatalogLacksStopsTheArmory()
    {
        var armory = new ArmoryRelaySnapshot([new ItemDefId("item_not_in_the_catalog")], []);

        Assert.Throws<KeyNotFoundException>(() => ArmoryRelayMapper.Map(Inventory([]), armory, _samples.Catalog));
    }

    [Fact]
    public void AGearModuleShowsItsRarityNameStatsAndDescription()
    {
        Assert.Equal(
            new ArmoryGearModel(_samples.Fang.Id, ItemRarity.Common, "Vampiric Fang", "COMMON", "+5 ATK · +25% LCH", "+5 Attack and +25% Leech."),
            ArmoryRelayMapper.Gear(_samples.Fang.Id, _samples.Fang));
    }

    [Fact]
    public void AGearModuleGrantingNoStatsShowsNoStatsLine()
    {
        var plain = new ItemDefinition(new ItemDefId("item_plain"), "Plain Module", "It grants nothing.", ItemRarity.Mythic);

        ArmoryGearModel gear = ArmoryRelayMapper.Gear(plain.Id, plain);

        Assert.Null(gear.Stats);
        Assert.Equal("MYTHIC", gear.RarityBadge);
    }

    [Fact]
    public void ASchematicShowsItsCostBadgesArtNameAndDescription()
    {
        ArmoryRequisitionModel offer = ArmoryRelayMapper.Requisition(Offer(_samples.RareOrder, 0), _samples.Catalog);

        Assert.Equal(_samples.RareOrder.Id, offer.Id);
        Assert.Equal(
            new ArmoryCardFaceModel(CardType.Order, CardRarity.Rare, "1", "ORDER", "RARE", "Orbital Lance", _samples.RareOrder.Description),
            offer.Face);
        Assert.Null(offer.UpgradedBadge);
        Assert.Equal(new CardArtSubject(CardType.Order, null, "Orbital Lance", _samples.RareOrder.Description), offer.Art);
    }

    [Fact]
    public void AnUpgradedSchematicIsCostedNamedBadgedAndDrawnAsUpgraded()
    {
        OfferedCardSnapshot upgraded = Offer(_samples.Banner, 1) with { Cost = new EnergyCostSnapshot(0, IsXCost: false, XBonus: 0) };

        ArmoryRequisitionModel offer = ArmoryRelayMapper.Requisition(upgraded, _samples.Catalog);

        Assert.Equal(("0", "Mana Relay +1", "+1 UPGRADED"), (offer.Face.Cost, offer.Face.Name, offer.UpgradedBadge));
        Assert.Equal(new CardArtSubject(CardType.Banner, _samples.Banner.Play.DeployUnitDefId, "Mana Relay +1", _samples.Banner.Description), offer.Art);
    }

    [Fact]
    public void ASchematicTheCatalogLacksStopsTheArmory()
    {
        var missing = new OfferedCardSnapshot(new CardDefId("card_not_in_the_catalog"), 0, new EnergyCostSnapshot(2, IsXCost: false, XBonus: 0), IsHero: false);

        Assert.Throws<KeyNotFoundException>(() => ArmoryRelayMapper.Requisition(missing, _samples.Catalog));
    }

    [Fact]
    public void ADeckCardShowsItsCostBadgesNameAndDescription()
    {
        ArmoryDeckCardModel card = ArmoryRelayMapper.DeckCard(_samples.Catalog.DeckCard(4, _samples.Banner));

        Assert.Equal(4, card.RunCardId);
        Assert.Equal(
            new ArmoryCardFaceModel(CardType.Banner, CardRarity.Common, "1", "BANNER", "COMMON", "Mana Relay", _samples.Banner.Description),
            card.Face);
        Assert.Null(card.EnchantmentBadge);
    }

    [Fact]
    public void AStarterDeckCardShowsNoRarityBadge()
    {
        ArmoryCardFaceModel face = ArmoryRelayMapper.DeckCard(_samples.Catalog.DeckCard(1, _samples.Unit)).Face;

        Assert.Equal((CardRarity.Starter, "UNIT"), (face.Rarity, face.TypeBadge));
        Assert.Null(face.RarityBadge);
    }

    [Fact]
    public void AnUpgradedEnchantedDeckCardShowsItsCostNameAndEnchantment()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(4, _samples.Banner);
        RunCardSnapshot card = printed with
        {
            Cost = new EnergyCostSnapshot(0, IsXCost: false, XBonus: 0),
            Loadout = printed.Loadout with { UpgradeLevel = 2, Enchantment = _samples.Bastion }
        };

        ArmoryDeckCardModel tile = ArmoryRelayMapper.DeckCard(card);

        Assert.Equal(("0", "Mana Relay +2"), (tile.Face.Cost, tile.Face.Name));
        Assert.Equal("✦ Bastion Plating", tile.EnchantmentBadge);
    }
}
