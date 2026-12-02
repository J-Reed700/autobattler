using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Market;

/// <summary>The cards an Act 3 Void Market stocks pre-upgraded, found among the first thirty seeds, and what buying one keeps.</summary>
public sealed class ActThreeShopTests
{
    private readonly RunAggregate? _targetRun;
    private readonly ShopCardOffer? _upgradedOffer;

    public ActThreeShopTests()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap act3Map = TestMaps.Linear(actNumber: 3, (MapNodeType.VoidMarket, null, null));
        TestContent content = VanguardWorld.Content(commander, act3Map);

        for (ulong seed = 1; seed <= 30 && _upgradedOffer is null; seed++)
        {
            RunAggregate candidate = Start(commander, act3Map, seed, content);
            Assert.Equal(RunOperationError.None, candidate.SelectNode(new MapNodeId(1)));
            _upgradedOffer = candidate.ActiveShop!.Cards.FirstOrDefault(static o => o.UpgradeLevel > 0);
            if (_upgradedOffer is not null)
            {
                _targetRun = candidate;
            }
        }
    }

    [Fact]
    public void AnActThreeMarketCanStockAPreUpgradedCard()
    {
        Assert.NotNull(_targetRun);
        Assert.NotNull(_upgradedOffer);
    }

    [Fact]
    public void BuyingAnUpgradedOfferKeepsItsUpgradeLevelInTheDeck()
    {
        Assert.NotNull(_targetRun);
        Assert.NotNull(_upgradedOffer);

        Assert.Equal(RunOperationError.None, _targetRun!.BuyShopCard(_upgradedOffer!.OfferIndex));
        Assert.Equal(_upgradedOffer.UpgradeLevel, _targetRun.Deck[^1].UpgradeLevel);
    }
}
