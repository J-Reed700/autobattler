using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class DraftTrialRunnerTests
{
    private const int Trials = 12;

    [Fact]
    public void TheAveragesTakeInEveryRunFromSeedOneToTheLast()
    {
        var simulator = new DraftRunSimulator(
            ShippedCatalog.Instance,
            DraftWorld.Create(ShippedCatalog.Instance),
            new DraftedCardUpgrade(ShippedCatalog.Instance),
            new StarterKit(ShippedCatalog.Instance));
        var entrant = new DraftEntrant(RealBattle.Vaelis, RosterIndex: 0, DraftPools.CardsFor(ShippedCatalog.Instance, RealBattle.Vaelis));
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, Trials);

        DraftAverages averages = new DraftTrialRunner(simulator).Run(entrant, conditions);

        DraftTrialOutcome[] runs = [.. Enumerable.Range(1, Trials).Select(seed => simulator.Simulate(entrant, conditions, (ulong)seed))];
        Assert.Equal(DraftTally.Sum(runs).AveragesOver(Trials), averages);
        Assert.NotEqual(DraftTally.Sum(runs.Skip(1)).AveragesOver(Trials), averages);
    }
}
