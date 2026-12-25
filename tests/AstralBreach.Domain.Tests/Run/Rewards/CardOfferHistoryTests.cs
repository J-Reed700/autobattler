using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>The memory of offered cards a run keeps, across seven skirmish rewards from a pool of thirty cards.</summary>
public sealed class CardOfferHistoryTests
{
    private readonly RunAggregate _run;

    public CardOfferHistoryTests()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap map = TestMaps.SkirmishRow();
        TestContent content = TestContent.ForRun(
            commander, VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp), [.. ThirtyCards(), .. VanguardWorld.StarterDeckCards(commander)], VanguardWorld.RelicPool(), map);
        _run = Start(commander, map, 999UL, content);
        for (int floor = 1; floor <= 7; floor++)
        {
            Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(floor)));
            Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
            Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        }
    }

    [Fact]
    public void TheHistoryKeepsTheLatestEighteenOfferedCards()
    {
        Assert.True(_run.RecentlyOfferedCardIds.Count <= CardOfferHistory.MaxRecentlyOffered);
        Assert.Equal(CardOfferHistory.MaxRecentlyOffered, _run.RecentlyOfferedCardIds.Count);
    }

    [Fact]
    public void TheHistoryHoldsNoCardTwice()
    {
        Assert.Equal(_run.RecentlyOfferedCardIds.Distinct().Count(), _run.RecentlyOfferedCardIds.Count);
    }

    /// <summary>Thirty common cards of the commander's faction, alternately units and orders.</summary>
    private static List<CardDefinition> ThirtyCards()
    {
        var pool = new List<CardDefinition>();
        for (int i = 0; i < 30; i++)
        {
            pool.Add(new CardDefinition(
                new CardDefId($"big_card_{i}"),
                $"Big {i}",
                "Desc",
                FactionTag: FactionTag.Aegis,
                new CardCost(1),
                new CardPlay(i % 2 == 0 ? CardType.Unit : CardType.Order, CardTargetRule.None),
                Rarity: CardRarity.Common));
        }

        return pool;
    }
}
