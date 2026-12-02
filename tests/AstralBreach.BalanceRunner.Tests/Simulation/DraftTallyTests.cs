using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class DraftTallyTests
{
    private static readonly int ThroughAct1 = DraftCampaign.FightsThroughAct(1);
    private static readonly int ThroughAct2 = DraftCampaign.FightsThroughAct(2);
    private static readonly int WholeCampaign = DraftCampaign.Fights.Length;

    [Fact]
    public void ARunThatClearedNothingClearsNoAct()
    {
        DraftTally tally = default(DraftTally).Plus(Run(0));

        Assert.Equal((0, 0, 0), (tally.Act1Clears, tally.Act2Clears, tally.FullClears));
    }

    [Fact]
    public void ARunClearsAnActOnceItHasClearedEveryFightThroughIt()
    {
        DraftTally justShortOfAct1 = default(DraftTally).Plus(Run(ThroughAct1 - 1));
        DraftTally atAct1 = default(DraftTally).Plus(Run(ThroughAct1));
        DraftTally justShortOfAct2 = default(DraftTally).Plus(Run(ThroughAct2 - 1));
        DraftTally atAct2 = default(DraftTally).Plus(Run(ThroughAct2));
        DraftTally justShortOfFull = default(DraftTally).Plus(Run(WholeCampaign - 1));
        DraftTally atFull = default(DraftTally).Plus(Run(WholeCampaign));

        Assert.Equal((0, 0, 0), (justShortOfAct1.Act1Clears, justShortOfAct1.Act2Clears, justShortOfAct1.FullClears));
        Assert.Equal((1, 0, 0), (atAct1.Act1Clears, atAct1.Act2Clears, atAct1.FullClears));
        Assert.Equal((1, 0, 0), (justShortOfAct2.Act1Clears, justShortOfAct2.Act2Clears, justShortOfAct2.FullClears));
        Assert.Equal((1, 1, 0), (atAct2.Act1Clears, atAct2.Act2Clears, atAct2.FullClears));
        Assert.Equal((1, 1, 0), (justShortOfFull.Act1Clears, justShortOfFull.Act2Clears, justShortOfFull.FullClears));
        Assert.Equal((1, 1, 1), (atFull.Act1Clears, atFull.Act2Clears, atFull.FullClears));
    }

    [Fact]
    public void ARunAddsItsFightsHpAndDotToTheSums()
    {
        DraftTally tally = default(DraftTally).Plus(new DraftTrialOutcome(FightsCleared: 4, FightsSimulated: 5, FinalHpPercent: 12.5, TotalUnattributedDot: 30));

        Assert.Equal(4, tally.FightsCleared);
        Assert.Equal(5, tally.FightsSimulated);
        Assert.Equal(12.5, tally.HpRemainingPercent);
        Assert.Equal(30, tally.UnattributedDot);
    }

    [Fact]
    public void TheSumTakesInEveryRunIncludingTheFirst()
    {
        DraftTrialOutcome[] runs =
        [
            new(FightsCleared: ThroughAct1, FightsSimulated: ThroughAct1, FinalHpPercent: 0.0, TotalUnattributedDot: 1),
            new(FightsCleared: ThroughAct2, FightsSimulated: ThroughAct2, FinalHpPercent: 0.0, TotalUnattributedDot: 2),
            new(FightsCleared: WholeCampaign, FightsSimulated: WholeCampaign, FinalHpPercent: 25.0, TotalUnattributedDot: 4)
        ];

        DraftTally sum = DraftTally.Sum(runs);

        Assert.Equal(new DraftTally(3, 2, 1, ThroughAct1 + ThroughAct2 + WholeCampaign, 25.0, 7, ThroughAct1 + ThroughAct2 + WholeCampaign), sum);
    }

    [Fact]
    public void ASumAddsFloatingPointFiguresOneAfterAnotherInTheOrderGiven()
    {
        double[] percents = [0.1, 0.2, 0.3, 1e16, -1e16];
        DraftTrialOutcome[] runs = [.. percents.Select(p => new DraftTrialOutcome(FightsCleared: 0, FightsSimulated: 1, FinalHpPercent: p, TotalUnattributedDot: 0))];

        double inOrder = percents.Aggregate(0.0, (total, p) => total + p);

        Assert.Equal(inOrder, DraftTally.Sum(runs).HpRemainingPercent);
        Assert.NotEqual(inOrder, DraftTally.Sum([.. runs.Reverse()]).HpRemainingPercent);
    }

    [Fact]
    public void TheAveragesKeepEachActsClearRateApart()
    {
        var tally = new DraftTally(Act1Clears: 8, Act2Clears: 4, FullClears: 1, FightsCleared: 40, HpRemainingPercent: 50.0, UnattributedDot: 30, FightsSimulated: 60);

        DraftAverages averages = tally.AveragesOver(10);

        Assert.Equal(80.0, averages.Act1ClearPercent);
        Assert.Equal(40.0, averages.Act2ClearPercent);
        Assert.Equal(10.0, averages.FullClearPercent);
        Assert.Equal(4.0, averages.AvgFightsCleared);
        Assert.Equal(5.0, averages.AvgHpRemainingPercent);
        Assert.Equal(0.5, averages.AvgUnattributedDotPerFight);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void AveragesOverNoRunsAreRefused(int runs)
    {
        var tally = new DraftTally(1, 1, 1, 10, 5.0, 1, FightsSimulated: 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => tally.AveragesOver(runs));
    }

    [Fact]
    public void AveragesOverATallyThatSimulatedNoFightAreRefused()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => default(DraftTally).AveragesOver(5));

        Assert.Contains("No fight was simulated", error.Message, StringComparison.Ordinal);
    }

    private static DraftTrialOutcome Run(int cleared) =>
        new(FightsCleared: cleared, FightsSimulated: cleared + 1, FinalHpPercent: 0.0, TotalUnattributedDot: 0);
}
