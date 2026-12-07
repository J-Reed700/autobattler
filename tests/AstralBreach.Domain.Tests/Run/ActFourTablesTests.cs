using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Verifies Act 4 scaling, shop stock, reward card rarity/upgrade odds, and mythic-leaning item drops through the
/// public Domain API, and confirms out-of-range acts (0 and 5) fail loudly.
/// </summary>
public sealed class ActFourTablesTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void SectorScalingPolicyScalesActFourAboveActThree()
    {
        SectorCombatScaling act3 = SectorScalingPolicy.Compute(3, 0, false, SectorModifier.None, 0);
        SectorCombatScaling act4 = SectorScalingPolicy.Compute(4, 0, false, SectorModifier.None, 0);

        Assert.Equal(1.54, act4.EnemyStats.HpMultiplier, precision: 4);
        Assert.Equal(1.38, act4.EnemyStats.DamageMultiplier, precision: 4);
        Assert.Equal(3, act4.EnemyStats.BonusArmor);
        Assert.Equal(0.09, act4.EnemyStats.BonusHaste, precision: 4);
        Assert.True(act4.EnemyStats.HpMultiplier > act3.EnemyStats.HpMultiplier);
        Assert.True(act4.EnemyStats.DamageMultiplier > act3.EnemyStats.DamageMultiplier);
        Assert.True(act4.EnemyStats.BonusArmor > act3.EnemyStats.BonusArmor);
        Assert.True(act4.EnemyStats.BonusHaste > act3.EnemyStats.BonusHaste);

        SectorCombatScaling act5 = SectorScalingPolicy.Compute(5, 0, false, SectorModifier.None, 0);
        Assert.Equal(1.74, act5.EnemyStats.HpMultiplier, precision: 4);
        Assert.Equal(1.52, act5.EnemyStats.DamageMultiplier, precision: 4);
        Assert.Equal(4, act5.EnemyStats.BonusArmor);
        Assert.Equal(0.12, act5.EnemyStats.BonusHaste, precision: 4);
        Assert.True(act5.EnemyStats.HpMultiplier > act4.EnemyStats.HpMultiplier);
        Assert.True(act5.EnemyStats.DamageMultiplier > act4.EnemyStats.DamageMultiplier);
    }

    [Fact]
    public void ActFourShopAndEliteRewardRollUpgradedCardsAndItemsWithoutError()
    {
        ActMap map = GenerateActFourMap(seed: 101UL);
        TestContent content = VanguardWorld.Content(_commander, map) with { Items = VanguardWorld.ItemPool().ToDictionary(static i => i.Id) };
        MapNode market = map.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.VoidMarket);
        MapNode elite = Assert.Single(map.GetFloorNodes(ActMapLayout.MythicVanguardFloor));

        int upgradedShopCards = 0;
        int upgradedRewardCards = 0;
        int mythicDrops = 0;

        for (ulong seed = 1; seed <= 25; seed++)
        {
            RunAggregate run = Start(_commander, map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(market.Id));
            Assert.NotNull(run.ActiveShop);
            upgradedShopCards += run.ActiveShop!.Cards.Count(static c => c.UpgradeLevel > 0);
            Assert.Equal(RunOperationError.None, run.LeaveShop());

            Assert.Equal(RunOperationError.None, run.SelectNode(elite.Id));
            Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
            BattleRewardState reward = run.PendingReward!;
            upgradedRewardCards += Enumerable.Range(0, reward.CardDraft.Choices.Count)
                .Count(i => reward.CardDraft.UpgradeLevel(i) > 0);
            if (reward.MajorSpoils.Item is { } itemId && content.Items[itemId].Rarity == ItemRarity.Mythic)
            {
                mythicDrops++;
            }
        }

        Assert.True(upgradedShopCards > 0, "Act 4 Void Market should offer upgraded cards.");
        Assert.True(upgradedRewardCards > 0, "Act 4 Elite rewards should offer upgraded cards.");
        Assert.True(mythicDrops > 0, "Act 4 Overclocked Elite should drop mythic items.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void OutOfRangeActsFailLoudlyInScalingAndMapGeneration(int invalidAct)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SectorScalingPolicy.Compute(invalidAct, 0, false, SectorModifier.None, 0));

        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        Assert.Throws<ArgumentOutOfRangeException>(() => generator.Generate(invalidAct, 1UL, [], []));
    }

    private static ActMap GenerateActFourMap(ulong seed)
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        EncounterDefinition[] encounters =
        [
            new(new EncounterDefId("enc_a4_elite"), "Breach Vanguard", [], EncounterTier.Elite, ActNumber: 4),
            new(new EncounterDefId("enc_a4_boss"), "Mythic Sovereign", [], EncounterTier.Boss, ActNumber: 4)
        ];
        return generator.Generate(RunActs.MythicFinal, seed, encounters, []);
    }
}
