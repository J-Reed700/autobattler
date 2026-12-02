using AstralBreach.BalanceRunner.Simulation;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class ParallelTrialsTests
{
    [Fact]
    public void EachTrialIsRunOnceWithItsSeedAndTheResultsComeBackInSeedOrder()
    {
        var results = ParallelTrials.Run(500, seed => seed * 3);

        Assert.Equal(Enumerable.Range(1, 500).Select(seed => (ulong)seed * 3), results);
    }

    [Fact]
    public void ASumOverTheResultsDoesNotDependOnWhichTrialFinishedFirst()
    {
        Func<ulong, double> trial = seed =>
        {
            // The first trials finish last, so a sum taken in finish order would differ from one taken in seed order.
            Thread.Sleep(seed < 4 ? 20 : 0);
            return 1.0 / seed;
        };

        double first = ParallelTrials.Run(40, trial).Aggregate(0.0, (sum, value) => sum + value);
        double second = ParallelTrials.Run(40, trial).Aggregate(0.0, (sum, value) => sum + value);
        double inSeedOrder = Enumerable.Range(1, 40).Aggregate(0.0, (sum, seed) => sum + (1.0 / seed));

        Assert.Equal(inSeedOrder, first);
        Assert.Equal(inSeedOrder, second);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void NoTrialsIsRejected(int trials)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ParallelTrials.Run(trials, seed => seed));
    }
}
