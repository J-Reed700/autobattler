using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class MarketOfferMapperTests
{
    private readonly MarketSamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void AnOfferIsInReachWithItsPriceOutOfReachWithLessAndSoldOnceBought()
    {
        var offers = new MarketOfferMapper(salvage: 50, _samples.Catalog);

        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.Available, "50 ◈", "ACQUIRE"), offers.Gear(new(0, _samples.Fang.Id, 50, false)).Price);
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.OutOfReach, "51 ◈", "LOCKED"), offers.Gear(new(0, _samples.Fang.Id, 51, false)).Price);
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.Sold, "SOLD", "SOLD"), offers.Gear(new(0, _samples.Fang.Id, 10, true)).Price);
    }

    [Fact]
    public void ASchematicShowsItsCardsBadgesArtNameAndDescription()
    {
        MarketCardOfferModel offer = Offers().Card(CardOffer(2, _samples.Unit, 60));

        Assert.Equal(2, offer.OfferIndex);
        Assert.Equal((CardType.Unit, CardRarity.Starter, false), (offer.Type, offer.Rarity, offer.Exotic));
        Assert.Equal(new MarketCardBadgesModel("3 ⚡", false, null, "STARTER", "UNIT"), offer.Badges);
        Assert.Equal(
            new MarketCardFaceModel(
                new CardArtSubject(CardType.Unit, _samples.Unit.Play.DeployUnitDefId, "Astral Railgunner", _samples.Unit.Description),
                "Astral Railgunner",
                false,
                _samples.Unit.Description),
            offer.Face);
    }

    [Fact]
    public void AnUpgradedSchematicBelowItsPrintedCostSaysSo()
    {
        ShopCardOfferSnapshot upgraded = CardOffer(0, _samples.Banner, 60) with { UpgradeLevel = 1, Cost = new EnergyCostSnapshot(0, false, 0) };

        MarketCardOfferModel offer = Offers().Card(upgraded);

        Assert.Equal(("0 ⚡", true), (offer.Badges.Cost, offer.Badges.CostBelowPrinted));
        Assert.Equal(("Mana Relay +1", true), (offer.Face.Name, offer.Face.Upgraded));
    }

    [Fact]
    public void OnlyAnExoticSchematicNamesItsFaction()
    {
        ShopCardOfferSnapshot offer = CardOffer(0, _samples.Banner, 60);

        Assert.Null(Offers().Card(offer).Badges.Faction);
        Assert.Equal(new MarketFactionBadgeModel("AEGIS", "aegis"), Offers().Card(offer with { IsExotic = true }).Badges.Faction);
    }

    [Fact]
    public void ASchematicTheCatalogLacksIsShownByItsIdAsACommonUnitWithNoFaction()
    {
        var missing = new ShopCardOfferSnapshot(0, new CardDefId("card_not_in_the_catalog"), 60, false, IsExotic: true, 0, new EnergyCostSnapshot(0, false, 0));

        MarketCardOfferModel offer = Offers().Card(missing);

        Assert.Equal((CardType.Unit, CardRarity.Common), (offer.Type, offer.Rarity));
        Assert.Equal(new MarketCardBadgesModel("0 ⚡", false, null, "COMMON", "UNIT"), offer.Badges);
        Assert.Equal(
            new MarketCardFaceModel(new CardArtSubject(CardType.Unit, null, "card_not_in_the_catalog", string.Empty), "card_not_in_the_catalog", false, string.Empty),
            offer.Face);
    }

    [Fact]
    public void GearAndRelicsShowTheirNameDescriptionAndRarity()
    {
        MarketGearOfferModel gear = Offers().Gear(new(3, _samples.Fang.Id, 50, false));
        MarketRelicOfferModel relic = Offers().Relic(new(4, _samples.Reaper.Id, 90, false));

        Assert.Equal((3, ItemRarity.Common, new MarketEmblemFaceModel("Vampiric Fang", _samples.Fang.Description, "COMMON")), (gear.OfferIndex, gear.Rarity, gear.Face));
        Assert.Equal((4, RelicRarity.Rare, new MarketEmblemFaceModel("Void Reaper", _samples.Reaper.Description, "RARE")), (relic.OfferIndex, relic.Rarity, relic.Face));
    }

    [Fact]
    public void GearAndRelicsTheCatalogLacksAreShownByTheirIdsAsCommons()
    {
        MarketGearOfferModel gear = Offers().Gear(new(0, new ItemDefId("item_not_in_the_catalog"), 50, false));
        MarketRelicOfferModel relic = Offers().Relic(new(0, new RelicDefId("relic_not_in_the_catalog"), 90, false));

        Assert.Equal((ItemRarity.Common, new MarketEmblemFaceModel("item_not_in_the_catalog", string.Empty, "COMMON")), (gear.Rarity, gear.Face));
        Assert.Equal((RelicRarity.Common, new MarketEmblemFaceModel("relic_not_in_the_catalog", string.Empty, "COMMON")), (relic.Rarity, relic.Face));
    }

    private MarketOfferMapper Offers() => new(salvage: 500, _samples.Catalog);
}
