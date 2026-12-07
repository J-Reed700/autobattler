using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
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
        Assert.Equal(ActTransitionKind.Standard, run.PendingActTransition!.Kind);
        Assert.False(run.PendingActTransition.CanExtract);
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
        Assert.Equal(ActTransitionKind.BreachThreshold, transition.Kind);
        Assert.True(transition.CanExtract);

        CosmeticDefId? bossDrop = transition.CosmeticReward;
        Assert.Equal(RunOperationError.None, run.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.Equal(RunVictoryTier.Standard, run.VictoryTier);
        Assert.Equal(bossDrop, run.VictoryCosmeticReward);
        Assert.Null(run.PendingActTransition);
    }

    [Fact]
    public void DescendingThroughActFourOpensVoidPortalAndAllowsMythicExtractionOrVoidAscendantVictory()
    {
        ActMap act3BossMap = TestMaps.Linear(3, (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null));
        ActMap act4Map = GenerateActFourMap();
        ActMap act5Map = GenerateActFiveMap();
        IContentDefinitions content = ContentWith(act3BossMap, act4Map, act5Map);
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
        Assert.Equal(RunVictoryTier.Standard, new RunOutcome(Victory: true, ActReached: 3, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 36).VictoryTier);
        Assert.Equal(RunVictoryTier.Mythic, new RunOutcome(Victory: true, ActReached: 4, BattlesWon: 12, ElitesDefeated: 3, FloorsCleared: 39).VictoryTier);
        Assert.Equal(RunVictoryTier.VoidAscendant, new RunOutcome(Victory: true, ActReached: 5, BattlesWon: 16, ElitesDefeated: 5, FloorsCleared: 45).VictoryTier);
        Assert.Equal(RunVictoryTier.None, new RunOutcome(Victory: false, ActReached: 5, BattlesWon: 15, ElitesDefeated: 5, FloorsCleared: 44).VictoryTier);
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

    private static ActMap GenerateActFourMap()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        EncounterDefinition[] encounters =
        [
            new(new EncounterDefId("enc_a4_elite"), "Breach Vanguard", [], EncounterTier.Elite, ActNumber: 4),
            new(new EncounterDefId("enc_a4_boss"), "Mythic Sovereign", [], EncounterTier.Boss, ActNumber: 4)
        ];
        return generator.Generate(RunActs.MythicFinal, 44UL, encounters, []);
    }

    private static ActMap GenerateActFiveMap()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        EncounterDefinition[] encounters =
        [
            new(new EncounterDefId("enc_a5_sk1"), "Void Skirmish 1", [], EncounterTier.Skirmish, ActNumber: 5),
            new(new EncounterDefId("enc_a5_sk2"), "Void Skirmish 2", [], EncounterTier.Skirmish, ActNumber: 5),
            new(new EncounterDefId("enc_a5_el1"), "Void Elite 1", [], EncounterTier.Elite, ActNumber: 5),
            new(new EncounterDefId("enc_a5_el2"), "Void Elite 2", [], EncounterTier.Elite, ActNumber: 5),
            new(new EncounterDefId("enc_a5_boss"), "Void Leviathan", [], EncounterTier.Boss, ActNumber: 5)
        ];
        AnomalyEventDefinition[] events = [new(new AnomalyEventDefId("evt_a5"), "Void Rift", "Rift", [])];
        return generator.Generate(RunActs.Total, 44UL, encounters, events);
    }

    private IContentDefinitions ContentWith(params ActMap[] maps)
    {
        TestContent baseContent = VanguardWorld.Content(_commander, maps[0]);
        var encounters = new Dictionary<EncounterDefId, EncounterDefinition>(baseContent.Encounters);
        var events = new Dictionary<AnomalyEventDefId, AnomalyEventDefinition>(baseContent.AnomalyEvents);
        foreach (ActMap map in maps)
        {
            foreach (MapNode node in map.Nodes)
            {
                if (node.EncounterId is { } id && !encounters.ContainsKey(id))
                {
                    EncounterTier tier = node.NodeType switch
                    {
                        MapNodeType.Boss => EncounterTier.Boss,
                        MapNodeType.Elite => EncounterTier.Elite,
                        _ => EncounterTier.Skirmish
                    };
                    encounters[id] = new EncounterDefinition(id, id.Value, [], tier, ActNumber: map.ActNumber);
                }

                if (node.EventId is { } eventId && !events.ContainsKey(eventId))
                {
                    events[eventId] = new AnomalyEventDefinition(eventId, eventId.Value, "Rift", []);
                }
            }
        }

        return baseContent with { Encounters = encounters, AnomalyEvents = events };
    }
}
