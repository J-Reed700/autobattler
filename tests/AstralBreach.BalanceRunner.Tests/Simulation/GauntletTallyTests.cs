using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class GauntletTallyTests
{
    [Fact]
    public void OneBattleIsATallyOfItsOwnFiguresAndWhetherItPlayedTheCard()
    {
        BattleTrialOutcome won = RealBattle.Outcome(won: true, hpLeft: 40, maxHp: 100, hpLeftPercent: 40.0, pulses: 7);
        BattleTrialOutcome lost = RealBattle.Outcome(won: false, hpLeft: 0, maxHp: 100, hpLeftPercent: 0.0, pulses: 9);

        Assert.Equal(new GauntletTally(Wins: 1, HpLeftPercent: 40.0, Pulses: 7, BattlesPlayingCard: 1), GauntletTally.Of(won, playedCard: true));
        Assert.Equal(new GauntletTally(Wins: 0, HpLeftPercent: 0.0, Pulses: 9, BattlesPlayingCard: 0), GauntletTally.Of(lost, playedCard: false));
    }

    [Fact]
    public void TheSumTakesInEveryBattleIncludingTheFirst()
    {
        GauntletTally[] battles =
        [
            GauntletTally.Of(RealBattle.Outcome(won: true, hpLeft: 10, maxHp: 100, hpLeftPercent: 10.0, pulses: 1), playedCard: true),
            GauntletTally.Of(RealBattle.Outcome(won: false, hpLeft: 0, maxHp: 100, hpLeftPercent: 0.0, pulses: 2), playedCard: false),
            GauntletTally.Of(RealBattle.Outcome(won: true, hpLeft: 30, maxHp: 100, hpLeftPercent: 30.0, pulses: 4), playedCard: true)
        ];

        Assert.Equal(new GauntletTally(Wins: 2, HpLeftPercent: 40.0, Pulses: 7, BattlesPlayingCard: 2), GauntletTally.Sum(battles));
    }

    [Fact]
    public void ASumAddsFloatingPointFiguresOneAfterAnotherInTheOrderGiven()
    {
        double[] percents = [0.1, 0.2, 0.3, 1e16, -1e16];
        GauntletTally[] battles = [.. percents.Select(p => new GauntletTally(0, p, 0, 0))];

        double inOrder = percents.Aggregate(0.0, (total, p) => total + p);

        Assert.Equal(inOrder, GauntletTally.Sum(battles).HpLeftPercent);
        Assert.NotEqual(inOrder, GauntletTally.Sum([.. battles.Reverse()]).HpLeftPercent);
    }

    [Fact]
    public void PlusAddsEveryFigureOfTheOtherTally()
    {
        var left = new GauntletTally(1, 2.5, 3, 4);
        var right = new GauntletTally(10, 20.25, 30, 40);

        Assert.Equal(new GauntletTally(11, 22.75, 33, 44), left.Plus(right));
    }

    [Fact]
    public void TheMetricsAreTheSumsOverTheBattles()
    {
        var tally = new GauntletTally(Wins: 3, HpLeftPercent: 45.0, Pulses: 30, BattlesPlayingCard: 1);

        GauntletMetrics metrics = tally.MetricsOver(4);

        Assert.Equal(75.0, metrics.WinRatePercent);
        Assert.Equal(11.25, metrics.AvgHpLeftPercent);
        Assert.Equal(7.5, metrics.AvgPulses);
        Assert.Equal(25.0, metrics.InjectedCardPlayRatePercent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void MetricsOverNonPositiveBattlesAreRefused(int battles)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => default(GauntletTally).MetricsOver(battles));
    }
}
