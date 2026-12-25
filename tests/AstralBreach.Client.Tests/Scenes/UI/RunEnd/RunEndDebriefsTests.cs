using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndDebriefsTests
{
    private readonly RunEndSamples _runs = new();

    [Fact]
    public void AWonRunIsCommendedAboveTheRulesItsBreachPutInForce()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(0);

        RunEndDebriefModel debrief = RunEndDebriefs.Commendation(_runs.Ended(RunPhase.Victory, 3), depth);

        Assert.Equal(
            new RunEndDebriefModel(
                true,
                "EXPEDITION COMMENDATION  ·  OPERATION COMPLETE",
                $"Commander {_runs.Content.Commander.Name} completed 3 of {RunActs.Total} sectors at Breach Depth 0 (Standard Breach), " +
                "surviving with 60/75 HP across 7 engagements and 2 elite eliminations.",
                BreachDepthText.ActiveModifiers(depth)),
            debrief);
    }

    [Fact]
    public void AMythicAndVoidVictoryReportTheirActualSectorProgress()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(0);

        RunEndDebriefModel mythic = RunEndDebriefs.Commendation(_runs.Ended(RunPhase.Victory, 4), depth);
        RunEndDebriefModel voidWin = RunEndDebriefs.Commendation(_runs.Ended(RunPhase.Victory, 5), depth);

        Assert.Contains($"cleared 4 of {RunActs.Total} sectors through the Mythic Breach", mythic.Summary);
        Assert.Contains($"completed all {RunActs.Total} sectors", voidWin.Summary);
    }

    [Fact]
    public void AVictoryWithoutAVictoryTierThrows()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(0);
        var invalid = _runs.Ended(RunPhase.Victory, 3);
        invalid = invalid with { Progress = invalid.Progress with { VictoryTier = RunVictoryTier.None } };

        Assert.Throws<InvalidOperationException>(() => RunEndDebriefs.Commendation(invalid, depth));
    }

    [Fact]
    public void EveryRuleInForceIsListedInOrder()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth);
        Assert.True(depth.ActiveRules.Count > 1);

        RunEndDebriefModel debrief = RunEndDebriefs.Commendation(_runs.Ended(RunPhase.Victory, 3), depth);

        Assert.Equal(BreachDepthText.ActiveModifiers(depth), debrief.Events);
    }

    [Fact]
    public void ALostRunsPostMortemShowsTheKillingBlowAndTheFatalLog()
    {
        RunEndDebriefModel debrief = RunEndDebriefs.PostMortem(_runs.Ended(RunPhase.Defeat, 2), "Felled by the Warden.", ["Shields down.", "Hull breached."]);

        Assert.Equal(
            new RunEndDebriefModel(false, "POST-MORTEM DEBRIEF  ·  FINAL COMBAT LOG", "Felled by the Warden.", "— Shields down.\n— Hull breached."),
            debrief);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void WithoutAKillingBlowThePostMortemSaysWhereTheCommanderFell(string? fatalSummary)
    {
        RunEndDebriefModel debrief = RunEndDebriefs.PostMortem(_runs.Ended(RunPhase.Defeat, 2), fatalSummary, []);

        Assert.Equal($"Commander fell during Act 2 of {RunActs.Total}. Telemetry archive sealed.", debrief.Summary);
        Assert.Null(debrief.Events);
    }

    [Fact]
    public void OnlyTheFatalLogsLastSixEntriesAreListed()
    {
        string[] log = ["1", "2", "3", "4", "5", "6", "7", "8"];

        RunEndDebriefModel debrief = RunEndDebriefs.PostMortem(_runs.Ended(RunPhase.Defeat, 2), "Felled.", log);

        Assert.Equal("— 3\n— 4\n— 5\n— 6\n— 7\n— 8", debrief.Events);
    }
}
