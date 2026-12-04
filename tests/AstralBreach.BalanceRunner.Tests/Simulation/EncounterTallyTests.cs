using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class EncounterTallyTests
{
    private static readonly long Dot = RealBattle.Fought().Telemetry.UnattributedStatusDamage;

    [Fact]
    public void OneTrialIsATallyOfItsOwnFigures()
    {
        EncounterTally won = EncounterTally.Of(RealBattle.Outcome(won: true, hpLeft: 40, maxHp: 100, hpLeftPercent: 40.0, pulses: 7));
        EncounterTally lost = EncounterTally.Of(RealBattle.Outcome(won: false, hpLeft: 0, maxHp: 100, hpLeftPercent: 0.0, pulses: 9));

        Assert.Equal(new EncounterTally(Wins: 1, HpLeft: 40, HpLeftPercent: 40.0, Pulses: 7, UnattributedDot: Dot), won);
        Assert.Equal(new EncounterTally(Wins: 0, HpLeft: 0, HpLeftPercent: 0.0, Pulses: 9, UnattributedDot: Dot), lost);
    }

    [Fact]
    public void TheSumTakesInEveryTrialIncludingTheFirst()
    {
        EncounterTally[] trials =
        [
            EncounterTally.Of(RealBattle.Outcome(won: true, hpLeft: 10, maxHp: 100, hpLeftPercent: 10.0, pulses: 1)),
            EncounterTally.Of(RealBattle.Outcome(won: false, hpLeft: 0, maxHp: 100, hpLeftPercent: 0.0, pulses: 2)),
            EncounterTally.Of(RealBattle.Outcome(won: true, hpLeft: 30, maxHp: 100, hpLeftPercent: 30.0, pulses: 4))
        ];

        EncounterTally sum = EncounterTally.Sum(trials);

        Assert.Equal(new EncounterTally(Wins: 2, HpLeft: 40, HpLeftPercent: 40.0, Pulses: 7, UnattributedDot: 3 * Dot), sum);
    }

    [Fact]
    public void ASumOfNoTrialsIsAnEmptyTally()
    {
        Assert.Equal(default, EncounterTally.Sum([]));
    }

    [Fact]
    public void ASumAddsFloatingPointFiguresOneAfterAnotherInTheOrderGiven()
    {
        double[] percents = [0.1, 0.2, 0.3, 1e16, -1e16];
        EncounterTally[] trials = [.. percents.Select(p => new EncounterTally(0, 0, p, 0, 0))];

        double inOrder = percents.Aggregate(0.0, (total, p) => total + p);

        Assert.Equal(inOrder, EncounterTally.Sum(trials).HpLeftPercent);
        Assert.NotEqual(inOrder, EncounterTally.Sum([.. trials.Reverse()]).HpLeftPercent);
    }

    [Fact]
    public void PlusAddsEveryFigureOfTheOtherTally()
    {
        var left = new EncounterTally(1, 2, 3.5, 4, 5);
        var right = new EncounterTally(10, 20, 30.25, 40, 50);

        Assert.Equal(new EncounterTally(11, 22, 33.75, 44, 55), left.Plus(right));
    }

    [Fact]
    public void TheAveragesAreTheSumsOverTheTrials()
    {
        var tally = new EncounterTally(Wins: 3, HpLeft: 90, HpLeftPercent: 45.0, Pulses: 30, UnattributedDot: 12);

        TrialAverages averages = tally.AveragesOver(4);

        Assert.Equal(75.0, averages.WinRatePercent);
        Assert.Equal(22.5, averages.AvgHpLeft);
        Assert.Equal(11.25, averages.AvgHpLeftPercent);
        Assert.Equal(7.5, averages.AvgPulses);
        Assert.Equal(3.0, averages.AvgUnattributedDot);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AveragesOverNonPositiveTrialsAreRefused(int trials)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => default(EncounterTally).AveragesOver(trials));
    }
}
