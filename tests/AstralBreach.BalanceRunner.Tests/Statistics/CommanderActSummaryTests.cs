using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class CommanderActSummaryTests
{
    [Fact]
    public void TheActsAreThoseTheRowsNameLowestFirst()
    {
        EncounterRow[] rows = [Row("a", "Tactical", act: 3, win: 10.0), Row("a", "Tactical", act: 1, win: 10.0), Row("b", "Tactical", act: 3, win: 10.0)];

        Assert.Equal([1, 3], CommanderActSummary.ActsOf(rows).ToArray());
    }

    [Fact]
    public void ACommandersWinRateIsAveragedPerActAndOverall()
    {
        EncounterRow[] rows =
        [
            Row("a", "Tactical", act: 1, win: 40.0),
            Row("a", "Tactical", act: 1, win: 60.0),
            Row("a", "Tactical", act: 2, win: 20.0)
        ];

        CommanderActRow row = Assert.Single(CommanderActSummary.Rows(rows, [1, 2]));

        Assert.Equal([50.0, 20.0], row.ActWinPercents.Select(p => p!.Value));
        Assert.Equal((40.0 + 60.0 + 20.0) / 3.0, row.OverallWinPercent);
    }

    [Fact]
    public void AnActTheCommanderNeverFoughtHasNoWinRate()
    {
        EncounterRow[] rows = [Row("a", "Tactical", act: 1, win: 40.0), Row("b", "Tactical", act: 2, win: 80.0)];

        var summary = CommanderActSummary.Rows(rows, [1, 2]);

        Assert.Equal([40.0, null], summary[0].ActWinPercents.ToArray());
        Assert.Equal([null, 80.0], summary[1].ActWinPercents.ToArray());
    }

    [Fact]
    public void ARowPerCommanderAndModeInTheOrderTheRowsFirstNameThem()
    {
        EncounterRow[] rows =
        [
            Row("b", "Tactical", act: 1, win: 10.0),
            Row("a", "Blitz", act: 1, win: 20.0),
            Row("b", "Blitz", act: 1, win: 30.0),
            Row("b", "Tactical", act: 1, win: 50.0)
        ];

        var summary = CommanderActSummary.Rows(rows, [1]);

        Assert.Equal([("b", "Tactical"), ("a", "Blitz"), ("b", "Blitz")], summary.Select(r => (r.CommanderId, r.ModeLabel)));
        Assert.Equal(30.0, summary[0].OverallWinPercent);
    }

    [Fact]
    public void TheMeanWinRateWeighsEveryRowTheSame()
    {
        Assert.Equal(25.0, WinRate.MeanPercent([Row("a", "Tactical", 1, 0.0), Row("a", "Tactical", 1, 50.0)]));
    }

    [Fact]
    public void NoRowsHaveNoMeanWinRate()
    {
        Assert.Throws<InvalidOperationException>(() => WinRate.MeanPercent([]));
    }

    private static EncounterRow Row(string commander, string mode, int act, double win) =>
        new(
            new EncounterCell(commander, mode, act, EncounterId: "enc", EncounterTier.Skirmish),
            new TrialAverages(WinRatePercent: win, AvgHpLeft: 0.0, AvgHpLeftPercent: 0.0, AvgPulses: 0.0, AvgUnattributedDot: 0.0),
            Status: "BALANCED");
}
