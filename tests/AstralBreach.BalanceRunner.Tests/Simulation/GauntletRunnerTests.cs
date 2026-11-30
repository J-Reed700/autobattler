using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class GauntletRunnerTests
{
    private static readonly ImmutableArray<EncounterDefinition> Gauntlet = GauntletEncounters.Resolve(ShippedCatalog.Instance);

    private static readonly TrialConditions Conditions = new(RealBattle.Mode, RealBattle.Depth, ScriptedBattles.Trials);

    [Fact]
    public void TheBaselineAddsEveryEncountersBattlesEncounterByEncounter()
    {
        var battles = new ScriptedBattles();
        BattleTrialOutcome[] bySeed = [.. Enumerable.Range(1, ScriptedBattles.Trials).Select(seed => battles.OutcomeOf((ulong)seed))];
        int count = Gauntlet.Length * ScriptedBattles.Trials;

        // Each encounter is summed from nothing, in seed order, and the encounters' sums are then added up.
        double perEncounter = bySeed.Aggregate(0.0, (sum, b) => sum + b.HpLeftPercent);
        double byEncounter = 0.0;
        double oneByOne = 0.0;
        foreach (EncounterDefinition unused in Gauntlet)
        {
            byEncounter += perEncounter;
            oneByOne = bySeed.Aggregate(oneByOne, (sum, b) => sum + b.HpLeftPercent);
        }

        GauntletMetrics metrics = new GauntletRunner(ShippedCatalog.Instance, RealBattle.ProfileBuilder, Gauntlet, battles.Fight)
            .RunBaseline(RealBattle.Vaelis, Conditions);

        // The averages only tell one grouping of the additions from another when the fixture makes those averages differ.
        Assert.NotEqual(byEncounter / count, oneByOne / count);
        Assert.Equal(Gauntlet.Length * bySeed.Count(b => b.Won) * 100.0 / count, metrics.WinRatePercent);
        Assert.Equal(byEncounter / count, metrics.AvgHpLeftPercent);
        Assert.Equal(Gauntlet.Length * bySeed.Sum(b => (long)b.Pulses) / (double)count, metrics.AvgPulses);
        Assert.Equal(0.0, metrics.InjectedCardPlayRatePercent);
    }

    [Fact]
    public void ACardInjectedIntoTheDecksIsCountedOnlyInTheBattlesThatPlayedIt()
    {
        var battles = new ScriptedBattles();
        int playing = Enumerable.Range(1, ScriptedBattles.Trials).Count(seed => ScriptedBattles.PlaysTheCard((ulong)seed));

        GauntletMetrics metrics = new GauntletRunner(ShippedCatalog.Instance, RealBattle.ProfileBuilder, Gauntlet, battles.Fight)
            .RunWithCard(RealBattle.Vaelis, Conditions, ScriptedBattles.PlayedCard);

        Assert.InRange(playing, 1, ScriptedBattles.Trials - 1);
        Assert.Equal(playing * 100.0 / ScriptedBattles.Trials, metrics.InjectedCardPlayRatePercent);
    }

    [Fact]
    public void TheRealBattleIsFoughtWhenNoneIsGiven()
    {
        ImmutableArray<EncounterDefinition> one = [Gauntlet[0]];

        GauntletMetrics metrics = new GauntletRunner(ShippedCatalog.Instance, RealBattle.ProfileBuilder, one)
            .RunBaseline(RealBattle.Vaelis, new TrialConditions(RealBattle.Mode, RealBattle.Depth, 2));

        Assert.True(metrics.AvgPulses > 0);
    }
}
