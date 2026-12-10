using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Domain.Tests.Run.MapGeneration;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>Verifies the Act 3 Breach Threshold and Act 4 Void Portal extraction vs. descent decisions.</summary>
public sealed class BreachThresholdTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void ExtractionIsRefusedOutsideActTransition()
    {
        ActMap map = TestMaps.Campaign(1);
        RunAggregate run = Start(_commander, map, 10UL, VanguardWorld.Content(_commander, map));

        Assert.Equal(RunOperationError.NoActTransition, run.ExtractForVictory());
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void ExtractionIsRefusedAfterActOneAndActTwoBosses(int actNumber)
    {
        RunAggregate run = BeatBossOf(actNumber);

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.Equal(ActTransitionKind.Standard, run.PendingActTransition!.Kind);
        Assert.False(run.PendingActTransition.CanExtract);
        Assert.Equal(RunOperationError.ExtractionNotAllowed, run.ExtractForVictory());
        Assert.Equal(RunPhase.ActTransition, run.Phase);
    }

    [Fact]
    public void ExtractingAfterActThreeClaimsStandardVictoryAndPreservesBossCosmetic()
    {
        RunAggregate run = BeatBossOf(RunActs.StandardFinal);

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        ActTransitionState transition = run.PendingActTransition!;
        Assert.Equal(RunActs.StandardFinal, transition.CompletedActNumber);
        Assert.Equal(RunActs.MythicFinal, transition.NextActNumber);
        Assert.Equal(ActTransitionKind.BreachThreshold, transition.Kind);
        Assert.True(transition.CanExtract);

        CosmeticDefId? bossDrop = transition.CosmeticReward;
        Assert.Equal(RunOperationError.None, run.ExtractForVictory());
        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.Equal(RunVictoryTier.Standard, run.VictoryTier);
        Assert.Equal(bossDrop, run.VictoryCosmeticReward);
        Assert.Null(run.PendingActTransition);
    }

    [Fact]
    public void DescendingThroughActFourOpensVoidPortalAndAllowsMythicExtractionOrVoidAscendantVictory()
    {
        ActMap act3BossMap = TestMaps.Linear(RunActs.StandardFinal, (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null));
        ActMap act4Map = GenerateActFourMap();
        ActMap act5Map = GenerateActFiveMap();
        IContentDefinitions content = ContentWithLaterActs(act3BossMap);
        RunAggregate run = Start(_commander, act3BossMap, 44UL, content);

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.NextAct(out int nextAct));
        Assert.Equal(RunActs.MythicFinal, nextAct);
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(act4Map));
        Assert.Equal(RunActs.MythicFinal, run.ActNumber);
        Assert.Equal(36, run.FloorsCleared);

        PlayActFourToVoidPortal(run, act4Map);
        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.Equal(ActTransitionKind.VoidPortal, run.PendingActTransition!.Kind);
        Assert.True(run.PendingActTransition.CanExtract);
        Assert.Equal(39, run.FloorsCleared);

        Assert.Equal(RunOperationError.None, run.NextAct(out int act5Number));
        Assert.Equal(RunActs.Total, act5Number);
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(act5Map));
        Assert.Equal(RunActs.Total, run.ActNumber);
        Assert.Equal(39, run.FloorsCleared);

        PlayActFiveToVoidBoss(run, act5Map);
        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.Equal(RunVictoryTier.VoidAscendant, run.VictoryTier);
        Assert.Equal(45, run.FloorsCleared);
    }

    [Fact]
    public void RunOutcomeComputesExactVictoryTierForAllActsAndDefeats()
    {
        Assert.Equal(RunVictoryTier.Standard, new RunOutcome(Victory: true, ActReached: RunActs.StandardFinal, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 36).VictoryTier);
        Assert.Equal(RunVictoryTier.Mythic, new RunOutcome(Victory: true, ActReached: RunActs.MythicFinal, BattlesWon: 12, ElitesDefeated: 3, FloorsCleared: 39).VictoryTier);
        Assert.Equal(RunVictoryTier.VoidAscendant, new RunOutcome(Victory: true, ActReached: RunActs.Total, BattlesWon: 16, ElitesDefeated: 5, FloorsCleared: 45).VictoryTier);
        Assert.Equal(RunVictoryTier.None, new RunOutcome(Victory: false, ActReached: RunActs.Total, BattlesWon: 15, ElitesDefeated: 5, FloorsCleared: 44).VictoryTier);
    }

    [Fact]
    public void WinningActBossesPreferMythicCosmeticDropsWhileEarlierActBossesDoNot()
    {
        var mythic = new CosmeticDefId("cos_mythic_crown");
        var rare = new CosmeticDefId("cos_rare_crown");
        HeroCosmeticDefinition BossCrown(CosmeticDefId id, CosmeticRarity rarity) =>
            TestCosmetics.InStyle(id.Value, CosmeticStyle.HaloTorus).OfRarity(rarity).UnlockedBy(new BattleTrophyUnlock(TrophyTier.ActBoss));
        Dictionary<CosmeticDefId, HeroCosmeticDefinition> cosmetics = new()
        {
            [mythic] = BossCrown(mythic, CosmeticRarity.Mythic),
            [rare] = BossCrown(rare, CosmeticRarity.Rare)
        };

        const int Seeds = 100;
        int CountMythicDrops(int actNumber)
        {
            ActMap map = TestMaps.Linear(actNumber, (MapNodeType.Boss, new EncounterDefId($"enc_boss_{actNumber}"), null));
            TestContent content = VanguardWorld.Content(_commander, map) with { Cosmetics = cosmetics };
            int hits = 0;
            for (ulong seed = 1; seed <= Seeds; seed++)
            {
                RunAggregate run = Start(_commander, map, seed, content);
                Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
                Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 65, NoCosmetics));
                CosmeticDefId? drop = run.Phase == RunPhase.Victory ? run.VictoryCosmeticReward : run.PendingActTransition!.CosmeticReward;
                if (drop == mythic)
                {
                    hits++;
                }
            }

            return hits;
        }

        int act2MythicDrops = CountMythicDrops(2);

        // A winning act's boss leans mythic: it drops them a clear tenth of the seeds more often than an earlier act's.
        const int Margin = Seeds / 10;
        foreach (int act in new[] { RunActs.StandardFinal, RunActs.MythicFinal, RunActs.Total })
        {
            int mythicDrops = CountMythicDrops(act);
            Assert.True(mythicDrops >= act2MythicDrops + Margin, $"Act {act} mythic drops ({mythicDrops}) should exceed Act 2 ({act2MythicDrops}) by {Margin}.");
        }
    }

    private static void PlayActFourToVoidPortal(RunAggregate run, ActMap act4Map)
    {
        MapNode forge = act4Map.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);
        MapNode elite = Assert.Single(act4Map.GetFloorNodes(ActMapLayout.MythicVanguardFloor));
        MapNode boss = act4Map.GetNode(act4Map.BossNodeId);

        Assert.Equal(RunOperationError.None, run.SelectNode(forge.Id));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(RunOperationError.None, run.SelectNode(elite.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(boss.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 75, NoCosmetics));
    }

    private static void PlayActFiveToVoidBoss(RunAggregate run, ActMap act5Map)
    {
        MapNode prepForge = act5Map.GetFloorNodes(ActMapLayout.VoidPrepFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);
        MapNode skirmish = act5Map.GetNode(prepForge.NextNodeIds[0]);
        MapNode riftElite = act5Map.GetFloorNodes(ActMapLayout.VoidRiftFloor).Single(static n => n.NodeType == MapNodeType.Elite);
        MapNode midForge = act5Map.GetFloorNodes(ActMapLayout.VoidVaultFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);
        MapNode vanguard = Assert.Single(act5Map.GetFloorNodes(ActMapLayout.VoidVanguardFloor));
        MapNode boss = act5Map.GetNode(act5Map.BossNodeId);

        Assert.Equal(RunOperationError.None, run.SelectNode(prepForge.Id));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(RunOperationError.None, run.SelectNode(skirmish.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(riftElite.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(midForge.Id));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(RunOperationError.None, run.SelectNode(vanguard.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(boss.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 75, NoCosmetics));
    }

    private RunAggregate BeatBossOf(int actNumber)
    {
        ActMap map = TestMaps.Linear(actNumber, (MapNodeType.Boss, new EncounterDefId($"enc_boss_{actNumber}"), null));
        RunAggregate run = Start(_commander, map, 31UL, VanguardWorld.Content(_commander, map));
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 65, NoCosmetics));
        return run;
    }

    private static ActMap GenerateActFourMap() =>
        new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()).Generate(
            RunActs.MythicFinal, 44UL, GeneratorTestContent.ActFourEncounters, [], GeneratorTestContent.EmptyUnits);

    private static ActMap GenerateActFiveMap() =>
        new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps())
            .Generate(RunActs.Total, 44UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);

    /// <summary>The world's content for <paramref name="map"/>, with the encounters and events Acts 4 and 5 draw from beside it.</summary>
    private IContentDefinitions ContentWithLaterActs(ActMap map)
    {
        TestContent baseContent = VanguardWorld.Content(_commander, map);
        var encounters = new Dictionary<EncounterDefId, EncounterDefinition>(baseContent.Encounters);
        foreach (EncounterDefinition encounter in GeneratorTestContent.ActFourEncounters.Concat(GeneratorTestContent.ActFiveEncounters))
        {
            encounters.Add(encounter.Id, encounter);
        }

        var events = new Dictionary<AnomalyEventDefId, AnomalyEventDefinition>(baseContent.AnomalyEvents);
        foreach (AnomalyEventDefinition anomaly in GeneratorTestContent.VoidEvents)
        {
            events.Add(anomaly.Id, anomaly);
        }

        return baseContent with { Encounters = encounters, AnomalyEvents = events };
    }
}
