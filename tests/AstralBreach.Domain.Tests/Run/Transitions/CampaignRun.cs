using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>
/// Plays the three-act campaign of <see cref="TestMaps.Campaign"/> up to the room a test is about. Each step asserts
/// the run accepted it, so a test that builds on a step the run refused fails there.
/// </summary>
internal static class CampaignRun
{
    /// <summary>Starts the campaign, with the campaign relic pool, and wins the Act 1 boss on 30 HP.</summary>
    public static RunAggregate StartAtFirstTransition()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap act1Map = TestMaps.Campaign(1);
        TestContent content = TestContent.ForRun(
            commander, VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp), VanguardWorld.CardPool(), VanguardWorld.CampaignRelicPool(), act1Map, TestMaps.Campaign(2), TestMaps.Campaign(3));
        RunAggregate run = Start(commander, act1Map, 0xFACE1234UL, content);
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 30, NoCosmetics));
        return run;
    }

    /// <summary>The campaign at its first transition, with the first relic it offers claimed.</summary>
    public static RunAggregate StartAfterClaimingTheFirstRelic()
    {
        RunAggregate run = StartAtFirstTransition();
        Assert.Equal(RunOperationError.None, run.ClaimActTransitionRelic(run.PendingActTransition!.RelicChoices[0]));
        return run;
    }

    /// <summary>The campaign advanced to Act 2 after claiming the first transition's first relic.</summary>
    public static RunAggregate StartInActTwo()
    {
        RunAggregate run = StartAfterClaimingTheFirstRelic();
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(TestMaps.Campaign(2)));
        return run;
    }

    /// <summary>Wins the Act 2 skirmish and then its boss, each on 40 HP, taking the skirmish's reward in between.</summary>
    public static void PlayActTwoThroughTheBoss(RunAggregate run)
    {
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
    }

    /// <summary>The campaign advanced to Act 3 straight from the transition after Act 2, claiming no relic there.</summary>
    public static RunAggregate StartInActThree()
    {
        RunAggregate run = StartInActTwo();
        PlayActTwoThroughTheBoss(run);
        Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(TestMaps.Campaign(3)));
        return run;
    }
}
