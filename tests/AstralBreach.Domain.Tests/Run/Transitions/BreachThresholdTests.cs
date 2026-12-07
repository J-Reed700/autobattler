using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>Verifies the post-Act 3 Breach Threshold choice (Extract for Standard Victory vs Descend into Act 4 Mythic Breach).</summary>
public sealed class BreachThresholdTests
{
    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void ExtractionIsRefusedOutsideActTransition()
    {
        ActMap map = TestMaps.Campaign(1);
        RunAggregate run = Start(_commander, map, 10UL, VanguardWorld.Content(_commander, map));

        Assert.Equal(RunOperationError.NoActTransition, run.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void ExtractionIsRefusedAfterActOneAndActTwoBosses(int actNumber)
    {
        RunAggregate run = BeatBossOf(actNumber);

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.False(run.PendingActTransition!.CanExtract);
        Assert.Equal(RunOperationError.ExtractionNotAllowed, run.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.ActTransition, run.Phase);
    }

    [Fact]
    public void ExtractingAfterActThreeClaimsStandardVictoryAndPreservesBossCosmetic()
    {
        RunAggregate run = BeatBossOf(RunActs.StandardFinal);

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        ActTransitionState transition = run.PendingActTransition!;
        Assert.Equal(3, transition.CompletedActNumber);
        Assert.Equal(4, transition.NextActNumber);
        Assert.True(transition.CanExtract);

        CosmeticDefId? bossDrop = transition.CosmeticReward;
        Assert.Equal(RunOperationError.None, run.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.False(run.IsMythicVictory);
        Assert.Equal(bossDrop, run.VictoryCosmeticReward);
        Assert.Null(run.PendingActTransition);
    }

    [Fact]
    public void DescendingFromActThreeIntoActFourPlaysThreeFloorsToMythicVictory()
    {
        ActMap act3BossMap = TestMaps.Linear(3, (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null));
        ActMap act4Map = GenerateActFourMap();
        IContentDefinitions content = ContentWith(act3BossMap, act4Map);
        RunAggregate run = Start(_commander, act3BossMap, 44UL, content);

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.True(run.PendingActTransition!.CanExtract);

        Assert.Equal(RunOperationError.None, run.NextAct(out int nextAct));
        Assert.Equal(RunActs.Total, nextAct);
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(act4Map));
        Assert.Equal(RunActs.Total, run.ActNumber);
        Assert.Equal(36, run.FloorsCleared);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        MapNode forge = act4Map.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);
        MapNode elite = Assert.Single(act4Map.GetFloorNodes(ActMapLayout.MythicVanguardFloor));
        MapNode boss = act4Map.GetNode(act4Map.BossNodeId);

        Assert.Equal(RunOperationError.None, run.SelectNode(forge.Id));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(37, run.FloorsCleared);

        Assert.Equal(RunOperationError.None, run.SelectNode(elite.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 80, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(38, run.FloorsCleared);

        Assert.Equal(RunOperationError.None, run.SelectNode(boss.Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 75, NoCosmetics));
        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.True(run.IsMythicVictory);
        Assert.Equal(39, run.FloorsCleared);
    }

    [Fact]
    public void RunOutcomeFlagsOnlyActFourVictoryAsMythic()
    {
        Assert.True(new RunOutcome(Victory: true, ActReached: 4, BattlesWon: 12, ElitesDefeated: 3, FloorsCleared: 39).IsMythicVictory);
        Assert.False(new RunOutcome(Victory: true, ActReached: 3, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 36).IsMythicVictory);
        Assert.False(new RunOutcome(Victory: false, ActReached: 4, BattlesWon: 11, ElitesDefeated: 3, FloorsCleared: 38).IsMythicVictory);
    }

    [Fact]
    public void WinningActBossesPreferMythicCosmeticDropsWhileEarlierActBossesDoNot()
    {
        var mythic = new CosmeticDefId("cos_mythic_crown");
        var rare = new CosmeticDefId("cos_rare_crown");
        var look = new CosmeticLook("m", "#ffffff", "#000000");
        Dictionary<CosmeticDefId, HeroCosmeticDefinition> cosmetics = new()
        {
            [mythic] = new(mythic, "Mythic Crown", "Boss", CosmeticSlot.Crown, CosmeticRarity.Mythic, look, "Boss"),
            [rare] = new(rare, "Rare Crown", "Boss", CosmeticSlot.Crown, CosmeticRarity.Rare, look, "Boss")
        };

        int CountMythicDrops(int actNumber)
        {
            ActMap map = TestMaps.Linear(actNumber, (MapNodeType.Boss, new EncounterDefId($"enc_boss_{actNumber}"), null));
            TestContent content = VanguardWorld.Content(_commander, map) with { Cosmetics = cosmetics };
            int hits = 0;
            for (ulong seed = 1; seed <= 100; seed++)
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
        int act3MythicDrops = CountMythicDrops(RunActs.StandardFinal);
        int act4MythicDrops = CountMythicDrops(RunActs.Total);

        Assert.True(act3MythicDrops > act2MythicDrops, $"Act 3 mythic drops ({act3MythicDrops}) should exceed Act 2 ({act2MythicDrops}).");
        Assert.Equal(act3MythicDrops, act4MythicDrops);
    }

    private RunAggregate BeatBossOf(int actNumber)
    {
        ActMap map = TestMaps.Linear(actNumber, (MapNodeType.Boss, new EncounterDefId($"enc_boss_{actNumber}"), null));
        RunAggregate run = Start(_commander, map, 31UL, VanguardWorld.Content(_commander, map));
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 65, NoCosmetics));
        return run;
    }

    private static ActMap GenerateActFourMap()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        EncounterDefinition[] encounters =
        [
            new(new EncounterDefId("enc_a4_elite"), "Breach Vanguard", [], EncounterTier.Elite, ActNumber: 4),
            new(new EncounterDefId("enc_a4_boss"), "Mythic Sovereign", [], EncounterTier.Boss, ActNumber: 4)
        ];
        return generator.Generate(RunActs.Total, 44UL, encounters, []);
    }

    private IContentDefinitions ContentWith(params ActMap[] maps)
    {
        TestContent baseContent = VanguardWorld.Content(_commander, maps[0]);
        var encounters = new Dictionary<EncounterDefId, EncounterDefinition>(baseContent.Encounters);
        foreach (MapNode node in maps.SelectMany(static m => m.Nodes))
        {
            if (node.EncounterId is { } id && !encounters.ContainsKey(id))
            {
                EncounterTier tier = node.NodeType switch
                {
                    MapNodeType.Boss => EncounterTier.Boss,
                    MapNodeType.Elite => EncounterTier.Elite,
                    _ => EncounterTier.Skirmish
                };
                encounters[id] = new EncounterDefinition(id, id.Value, [], tier, ActNumber: 4);
            }
        }

        return baseContent with { Encounters = encounters };
    }
}
