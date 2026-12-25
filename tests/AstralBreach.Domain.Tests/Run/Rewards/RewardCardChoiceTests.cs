using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>The card types a reward offers when the pool is dominated by one of them.</summary>
public sealed class RewardCardChoiceTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void RewardsOfferMoreThanOneCardTypeWhileThePoolHasAnother()
    {
        // Pool dominated by Orders plus 1 Unit so PickScaledRewardCards (3 choices) must pick the Unit instead of 3 Orders.
        List<CardDefinition> diversePool = OrdersAndOneUnit();
        Dictionary<CardDefId, CardDefinition> poolById = diversePool.ToDictionary(static c => c.Id);
        ActMap map = TestMaps.SkirmishRow();
        TestContent content = TestContent.ForRun(
            _commander, VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp), [.. diversePool, .. VanguardWorld.StarterDeckCards(_commander)], VanguardWorld.RelicPool(), map);

        // Even with 12 Orders vs 1 Unit, across seeds every 3-card reward contains >1 CardType when another exists.
        for (ulong seed = 10; seed <= 25; seed++)
        {
            RunAggregate testRun = Start(_commander, map, seed, content);
            Assert.Equal(RunOperationError.None, testRun.SelectNode(new MapNodeId(1)));
            Assert.Equal(RunOperationError.None, testRun.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
            int distinctTypes = testRun.PendingReward!.CardDraft.Choices.Select(id => poolById[id].Play.CardType).Distinct().Count();
            Assert.True(distinctTypes >= 2);
        }
    }

    /// <summary>Twelve orders and a single unit, all common cards of the commander's faction.</summary>
    private static List<CardDefinition> OrdersAndOneUnit()
    {
        var pool = new List<CardDefinition>();
        for (int i = 0; i < 12; i++)
        {
            pool.Add(new CardDefinition(
                new CardDefId($"order_{i}"),
                $"Order {i}",
                "Order",
                FactionTag: FactionTag.Aegis,
                new CardCost(1),
                new CardPlay(CardType.Order, CardTargetRule.AnyEnemy),
                Rarity: CardRarity.Common));
        }

        pool.Add(new CardDefinition(new CardDefId("sole_unit"), "Sole Unit", "Unit", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_sole")), Rarity: CardRarity.Common));
        return pool;
    }
}
