using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

public sealed class BossAwakeningTests
{
    [Fact]
    public void AnUnvisitedNormalBossOnTheMapCanBeAwakenedOnce()
    {
        RunAggregate run = StartCampaignRun(actNumber: 1);

        Assert.True(run.CanAwakenActBoss());
        Assert.Equal(SectorModifier.None, run.Map.GetNode(run.Map.BossNodeId).Modifier);

        run.AwakenActBoss();

        Assert.Equal(SectorModifier.Overclocked, run.Map.GetNode(run.Map.BossNodeId).Modifier);
        Assert.False(run.CanAwakenActBoss());
        Assert.Throws<InvalidOperationException>(() => run.AwakenActBoss());
    }

    [Fact]
    public void AwakenActBossRefusesWhenNotInMapNavigationPhase()
    {
        RunAggregate run = StartCampaignRun(actNumber: 1);
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));

        Assert.Equal(RunPhase.InBattle, run.Phase);
        Assert.False(run.CanAwakenActBoss());
        Assert.Throws<InvalidOperationException>(() => run.AwakenActBoss());
    }

    [Fact]
    public void DefeatingAnAwakenedBossGrantsOverclockedSalvageAndGuaranteedBonusRelic()
    {
        RunAggregate run = StartCampaignRun(actNumber: 1);
        int salvageBefore = run.Salvage;
        int relicsBefore = run.Relics.Count;

        run.AwakenActBoss();
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        int expectedSalvage = BattleSalvage.ForBoss(1, SectorModifier.Overclocked);
        Assert.True(expectedSalvage > BattleSalvage.ForBoss(1));
        Assert.Equal(salvageBefore + expectedSalvage, run.Salvage);

        ActTransitionState transition = Assert.IsType<ActTransitionState>(run.PendingActTransition);
        Assert.Equal(expectedSalvage, transition.Awards.SalvageAwarded);
        RelicDefId bonusRelic = Assert.IsType<RelicDefId>(transition.Awards.BonusRelicId);
        Assert.Equal(relicsBefore + 1, run.Relics.Count);
        Assert.Contains(bonusRelic, run.Relics);
        Assert.DoesNotContain(bonusRelic, transition.RelicChoices);
    }

    [Fact]
    public void DefeatingAnUnawakenedBossGrantsStandardSalvageAndNoBonusRelic()
    {
        RunAggregate run = StartCampaignRun(actNumber: 1);
        int salvageBefore = run.Salvage;
        int relicsBefore = run.Relics.Count;

        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));

        ActTransitionState transition = Assert.IsType<ActTransitionState>(run.PendingActTransition);
        Assert.Equal(BattleSalvage.ForBoss(1), transition.Awards.SalvageAwarded);
        Assert.Equal(salvageBefore + BattleSalvage.ForBoss(1), run.Salvage);
        Assert.Null(transition.Awards.BonusRelicId);
        Assert.Equal(relicsBefore, run.Relics.Count);
    }

    [Fact]
    public void DefeatingAnAwakenedActFiveBossGrantsOverclockedSalvageAndBonusRelicBeforeVoidAscendantVictory()
    {
        RunAggregate run = StartCampaignRun(actNumber: RunActs.Total);
        int salvageBefore = run.Salvage;
        int relicsBefore = run.Relics.Count;

        Assert.True(run.CanAwakenActBoss());
        run.AwakenActBoss();
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));

        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.Equal(RunVictoryTier.VoidAscendant, run.VictoryTier);
        Assert.Equal(salvageBefore + BattleSalvage.ForBoss(RunActs.Total, SectorModifier.Overclocked), run.Salvage);
        Assert.Equal(relicsBefore + 1, run.Relics.Count);
    }

    private static RunAggregate StartCampaignRun(int actNumber)
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        var bossId = new MapNodeId(1);
        var bossNode = new MapNode(
            bossId,
            new MapNodePlacement(Floor: 0, Lane: 0),
            MapNodeType.Boss,
            new EncounterDefId($"enc_act{actNumber}_boss"),
            EventId: null,
            NextNodeIds: []);
        var map = new ActMap(actNumber, totalFloors: 1, lanesPerFloor: 1, [bossNode], bossId);
        TestContent content = TestContent.ForRun(
            commander,
            VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp),
            VanguardWorld.CardPool(),
            VanguardWorld.CampaignRelicPool(),
            map);
        return Start(commander, map, 0xBEEF1234UL, content);
    }
}
