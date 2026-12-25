using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Market;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Market.MarketSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

public sealed class MarketOfferMapperTests
{
    private readonly MarketSamples _samples = new(ShippedContent.Catalog);

    /// <summary>Whether an offer is in reach is the shop's answer for its price; a sold one is sold either way.</summary>
    [Fact]
    public void AnOfferIsInReachOrOutOfReachAsItsPriceSaysAndSoldOnceBought()
    {
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.Available, "50 ◈", "ACQUIRE"), Offers().Gear(new(0, _samples.Fang.Id, InReach(50), false)).Price);
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.OutOfReach, "50 ◈", "LOCKED"), Offers().Gear(new(0, _samples.Fang.Id, OutOfReach(50), false)).Price);
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.Sold, "SOLD", "SOLD"), Offers().Gear(new(0, _samples.Fang.Id, InReach(10), true)).Price);
        Assert.Equal(new MarketOfferPriceModel(MarketOfferState.Sold, "SOLD", "SOLD"), Offers().Gear(new(0, _samples.Fang.Id, OutOfReach(10), true)).Price);
    }

    [Fact]
    public void ASchematicShowsItsCardsBadgesArtNameAndDescription()
    {
        MarketCardOfferModel offer = Offers().Card(CardOffer(2, _samples.Unit, InReach(60)));

        Assert.Equal(2, offer.OfferIndex);
        Assert.Equal((CardType.Unit, CardRarity.Starter, false), (offer.Type, offer.Rarity, offer.Exotic));
        Assert.Equal(new MarketCardBadgesModel(new EnergyCostSnapshot(3, false, 0), false, null, null, "UNIT"), offer.Badges);
        Assert.Equal(
            new MarketCardFaceModel(
                new CardArtSubject(CardType.Unit, _samples.Unit.Play.DeployUnitDefId, null, PromotionStage.Base),
                "Astral Railgunner",
                false,
                _samples.Unit.Description),
            offer.Face);
    }

    [Fact]
    public void APromotedSchematicsTypeBadgeCarriesItsStarsAndABaseOneDoesNot()
    {
        ShopCardOfferSnapshot baseOffer = CardOffer(0, _samples.Unit, InReach(60));
        ShopCardOfferSnapshot veteran = baseOffer with { Card = baseOffer.Card with { StartingTier = PromotionTiers.Veteran } };

        Assert.Equal(CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran), Offers().Card(veteran).Badges.Type);
        Assert.Equal("UNIT", Offers().Card(baseOffer).Badges.Type);
    }

    [Fact]
    public void AnUpgradedSchematicBelowItsPrintedCostSaysSo()
    {
        ShopCardOfferSnapshot baseOffer = CardOffer(0, _samples.Banner, InReach(60));
        ShopCardOfferSnapshot upgraded = baseOffer with
        {
            Card = baseOffer.Card with { UpgradeLevel = 1, Cost = new EnergyCostSnapshot(0, false, 0) { IsBelowPrintedCost = true } }
        };

        MarketCardOfferModel offer = Offers().Card(upgraded);

        Assert.Equal((new EnergyCostSnapshot(0, false, 0) { IsBelowPrintedCost = true }, true), (offer.Badges.Cost, offer.Badges.CostBelowPrinted));
        Assert.Equal(("Mana Relay +1", true), (offer.Face.Name, offer.Face.Upgraded));
    }

    [Fact]
    public void OnlyAnExoticSchematicNamesItsFaction()
    {
        ShopCardOfferSnapshot offer = CardOffer(0, _samples.Banner, InReach(60));

        Assert.Null(Offers().Card(offer).Badges.Faction);
        Assert.Equal(new MarketFactionBadgeModel("AEGIS DIRECTORATE", FactionTag.Aegis), Offers().Card(offer with { IsExotic = true }).Badges.Faction);
    }

    [Fact]
    public void ASchematicTheCatalogLacksStopsTheMarket()
    {
        var missing = new ShopCardOfferSnapshot(
            0,
            new OfferedCardSnapshot(new CardDefId("card_not_in_the_catalog"), 0, PromotionTiers.Base, new EnergyCostSnapshot(0, false, 0), IsHero: false),
            InReach(60),
            false,
            IsExotic: true);

        Assert.Throws<KeyNotFoundException>(() => Offers().Card(missing));
    }

    [Fact]
    public void GearAndRelicsShowTheirNameDescriptionAndRarity()
    {
        MarketGearOfferModel gear = Offers().Gear(new(3, _samples.Fang.Id, InReach(50), false));
        MarketRelicOfferModel relic = Offers().Relic(new(4, _samples.Reaper.Id, InReach(90), false));

        Assert.Equal((3, ItemRarity.Common, new MarketEmblemFaceModel("Vampiric Fang", _samples.Fang.Description, "COMMON", _samples.Fang.ArtKind!.Value)), (gear.OfferIndex, gear.Rarity, gear.Face));
        Assert.Equal((4, RelicRarity.Rare, new MarketEmblemFaceModel("Void Reaper", _samples.Reaper.Description, "RARE", _samples.Reaper.ArtKind!.Value)), (relic.OfferIndex, relic.Rarity, relic.Face));
    }

    [Fact]
    public void GearOrARelicTheCatalogLacksStopsTheMarket()
    {
        Assert.Throws<KeyNotFoundException>(() => Offers().Gear(new(0, new ItemDefId("item_not_in_the_catalog"), InReach(50), false)));
        Assert.Throws<KeyNotFoundException>(() => Offers().Relic(new(0, new RelicDefId("relic_not_in_the_catalog"), InReach(90), false)));
    }

    private MarketOfferMapper Offers() => new(_samples.Catalog);
}
