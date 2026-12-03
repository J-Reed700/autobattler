using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class EncounterTrialRunnerTests
{
    private static readonly EncounterDefinition Encounter = GauntletEncounters.Resolve(ShippedContent.Catalog)[0];

    [Fact]
    public void TheTallyHoldsEverySeedsBattleAndAddsTheirFiguresInSeedOrder()
    {
        var battles = new ScriptedBattles();
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, ScriptedBattles.Trials);

        EncounterTally tally = new EncounterTrialRunner(ShippedContent.Catalog, battles.Fight).Run(
            RealBattle.Vaelis,
            RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, actNumber: 1),
            Encounter,
            conditions);

        BattleTrialOutcome[] bySeed = [.. Enumerable.Range(1, ScriptedBattles.Trials).Select(seed => battles.OutcomeOf((ulong)seed))];
        double inSeedOrder = bySeed.Aggregate(0.0, (sum, b) => sum + b.HpLeftPercent);
        double backwards = bySeed.Reverse().Aggregate(0.0, (sum, b) => sum + b.HpLeftPercent);

        Assert.NotEqual(inSeedOrder, backwards);
        Assert.Equal(bySeed.Count(b => b.Won), tally.Wins);
        Assert.Equal(bySeed.Sum(b => (long)b.HpLeft), tally.HpLeft);
        Assert.Equal(bySeed.Sum(b => (long)b.Pulses), tally.Pulses);
        Assert.Equal(bySeed.Sum(b => b.Telemetry.UnattributedStatusDamage), tally.UnattributedDot);
        Assert.Equal(inSeedOrder, tally.HpLeftPercent);
    }

    [Fact]
    public void TheRealBattleIsFoughtWhenNoneIsGiven()
    {
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, 2);

        EncounterTally tally = new EncounterTrialRunner(ShippedContent.Catalog).Run(
            RealBattle.Vaelis,
            RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, actNumber: 1),
            Encounter,
            conditions);

        Assert.True(tally.Pulses > 0);
    }
}
