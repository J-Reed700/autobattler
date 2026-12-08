using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Reward;

public sealed class DraftCardModelTests
{
    private static readonly CardDefId ManaRelay = new("card_mana_relay");
    private static readonly CardDefId Seraphina = new("card_seraphina_solar_vanguard");

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void ADraftCardShowsItsCostTypeAndName()
    {
        CardDefinition relay = _catalog.GetCard(ManaRelay);
        var offer = new OfferedCardSnapshot(ManaRelay, UpgradeLevel: 0, PromotionTiers.Base, new EnergyCostSnapshot(2, IsXCost: false, XBonus: 0), IsHero: false);

        Assert.Equal(
            new DraftCardModel(ManaRelay, new CardArtSubject(CardType.Banner, relay.Play.DeployUnitDefId, relay.Name, relay.Description, PromotionStage.Base), CardCostText.For(offer.Cost), "BANNER · COMMON", IsHero: false, "Mana Relay", IsUpgraded: false),
            DraftCardModel.For(offer, relay));
    }

    [Fact]
    public void AnUpgradedCardCarriesItsLevel()
    {
        var offer = new OfferedCardSnapshot(ManaRelay, UpgradeLevel: 1, PromotionTiers.Base, new EnergyCostSnapshot(1, IsXCost: false, XBonus: 0), IsHero: false);

        DraftCardModel card = DraftCardModel.For(offer, _catalog.GetCard(ManaRelay));

        Assert.Equal(("Mana Relay +1", true), (card.Name, card.IsUpgraded));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ACardIsAHeroExactlyWhenItsOfferSaysSoWhateverItsRarity(bool isHero)
    {
        var offer = new OfferedCardSnapshot(Seraphina, UpgradeLevel: 0, PromotionTiers.Base, new EnergyCostSnapshot(4, IsXCost: false, XBonus: 0), isHero);

        DraftCardModel card = DraftCardModel.For(offer, _catalog.GetCard(Seraphina));

        Assert.Equal(("UNIT · HEROIC", isHero), (card.TypeText, card.IsHero));
    }

    [Fact]
    public void AStarterCardShowsItsTypeAloneWithNoRarityBadge()
    {
        CardDefinition starter = _catalog.Cards.Values.First(card => card.Rarity == CardRarity.Starter);
        var offer = new OfferedCardSnapshot(starter.Id, UpgradeLevel: 0, PromotionTiers.Base, new EnergyCostSnapshot(1, IsXCost: false, XBonus: 0), IsHero: false);

        Assert.Equal(BadgeText.For(starter.Play.CardType), DraftCardModel.For(offer, starter).TypeText);
    }

    [Fact]
    public void APromotedCardShowsItsStarsAndTheStageOfItsPortrait()
    {
        CardDefinition unit = _catalog.GetCard(Seraphina);
        var offer = new OfferedCardSnapshot(Seraphina, UpgradeLevel: 0, PromotionTiers.Apex, new EnergyCostSnapshot(4, IsXCost: false, XBonus: 0), IsHero: false);

        DraftCardModel card = DraftCardModel.For(offer, unit);

        Assert.Equal(PromotionStage.Apex, card.Art.StartingStage);
        Assert.Equal(unit.Play.DeployUnitDefId, card.Art.DeployUnit);
        Assert.EndsWith(PromotionStageText.Stars(PromotionTiers.Apex), card.TypeText, StringComparison.Ordinal);
    }
}
