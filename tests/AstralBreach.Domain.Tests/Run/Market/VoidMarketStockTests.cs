using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>The six card slots a Void Market stocks: curated by card type, the last an exotic off-faction card when the pool has one.</summary>
public sealed class VoidMarketStockTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();
    private readonly ActMap _map = TestMaps.Linear((MapNodeType.VoidMarket, null, null));
    private readonly Dictionary<CardDefId, CardDefinition> _richPoolById;
    private readonly ShopState _shop;

    public VoidMarketStockTests()
    {
        List<CardDefinition> richPool =
        [
            .. VanguardWorld.CardPool(),
            new CardDefinition(new CardDefId("card_exotic_chrono"), "Chrono Reaver", "Exotic unit", FactionTag: "chrono", new CardCost(2),
                new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_chrono")), Rarity: CardRarity.Rare),
            new CardDefinition(new CardDefId("card_exotic_ossuary"), "Ossuary Malediction", "Exotic order", FactionTag: "ossuary", new CardCost(1),
                new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Heroic)
        ];
        _richPoolById = richPool.ToDictionary(static c => c.Id);
        TestContent content = TestContent.ForRun(_commander, VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp), richPool, VanguardWorld.RelicPool(), _map);
        RunAggregate run = Start(_commander, _map, 0xCAFE01UL, content);
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        _shop = run.ActiveShop!;
    }

    [Fact]
    public void AMarketStocksSixDistinctCards()
    {
        Assert.Equal(6, _shop.Cards.Count);
        Assert.Equal(6, _shop.Cards.Select(static c => c.CardDefId).Distinct().Count());
    }

    [Fact]
    public void TheFirstFiveSlotsAreCuratedByCardType()
    {
        Assert.Equal(CardType.Unit, _richPoolById[_shop.Cards[0].CardDefId].Play.CardType);
        Assert.Equal(CardType.Unit, _richPoolById[_shop.Cards[1].CardDefId].Play.CardType);
        Assert.Equal(CardType.Order, _richPoolById[_shop.Cards[2].CardDefId].Play.CardType);
        Assert.Equal(CardType.Order, _richPoolById[_shop.Cards[3].CardDefId].Play.CardType);
        Assert.True(_richPoolById[_shop.Cards[4].CardDefId].Play.CardType is CardType.Banner or CardType.Augment);
    }

    [Fact]
    public void TheSixthSlotIsAnExoticCardOfAnotherFaction()
    {
        ShopCardOffer exoticOffer = _shop.Cards[5];
        CardDefinition exoticCard = _richPoolById[exoticOffer.CardDefId];

        Assert.True(exoticOffer.IsExotic);
        Assert.False(string.Equals(exoticCard.FactionTag, _commander.FactionTag, StringComparison.OrdinalIgnoreCase));
        Assert.False(FactionTags.IsNeutral(exoticCard.FactionTag));
    }

    [Fact]
    public void APoolWithoutOffFactionCardsCannotStockAMarket()
    {
        // Content must stock the exotic shelf; a pool with none is refused rather than quietly stocking five cards or a starter.
        TestContent monoPool = VanguardWorld.Content(_commander, _map) with
        {
            Cards = VanguardWorld.Content(_commander, _map).Cards.Values
                .Where(static card => card.FactionTag != ShelfFillers.ForeignFaction)
                .ToDictionary(static card => card.Id)
        };
        RunAggregate run = Start(_commander, _map, 0xCAFE02UL, monoPool);

        Assert.Throws<InvalidOperationException>(() => run.SelectNode(new MapNodeId(1)));
    }
}
