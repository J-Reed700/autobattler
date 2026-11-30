using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class EncounterTrialRunnerTests
{
    // Enough trials that adding the win percentages in another order gives another double.
    private const int Trials = 24;

    [Fact]
    public void TheTallyHoldsEverySeedsBattleAndAddsTheirFiguresInSeedOrder()
    {
        (EncounterDefinition encounter, List<BattleTrialOutcome> battles) = FirstEncounterWhoseSumDependsOnOrder();
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, Trials);

        EncounterTally tally = new EncounterTrialRunner(ShippedCatalog.Instance).Run(
            RealBattle.Vaelis,
            RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, actNumber: 1),
            encounter,
            conditions);

        double inSeedOrder = 0.0;
        foreach (BattleTrialOutcome battle in battles)
        {
            inSeedOrder += battle.HpLeftPercent;
        }

        Assert.Equal(battles.Count(b => b.Won), tally.Wins);
        Assert.Equal(battles.Sum(b => (long)b.HpLeft), tally.HpLeft);
        Assert.Equal(battles.Sum(b => (long)b.Pulses), tally.Pulses);
        Assert.Equal(battles.Sum(b => b.Telemetry.UnattributedStatusDamage), tally.UnattributedDot);
        Assert.Equal(inSeedOrder, tally.HpLeftPercent);
    }

    /// <summary>The first encounter of the gauntlet whose win percentages add up differently in reverse order, so a runner that adds them in any other order than the seeds' is caught.</summary>
    private static (EncounterDefinition Encounter, List<BattleTrialOutcome> Battles) FirstEncounterWhoseSumDependsOnOrder()
    {
        foreach (EncounterDefinition encounter in GauntletEncounters.Resolve(ShippedCatalog.Instance))
        {
            List<BattleTrialOutcome> battles = [.. Enumerable.Range(1, Trials).Select(seed => RealBattle.Fight(encounter, (ulong)seed))];
            double forward = battles.Aggregate(0.0, (sum, b) => sum + b.HpLeftPercent);
            double backward = battles.AsEnumerable().Reverse().Aggregate(0.0, (sum, b) => sum + b.HpLeftPercent);
            if (forward != backward)
            {
                return (encounter, battles);
            }
        }

        throw new InvalidOperationException("No gauntlet encounter has win percentages that add up differently in reverse order; use more trials.");
    }
}
