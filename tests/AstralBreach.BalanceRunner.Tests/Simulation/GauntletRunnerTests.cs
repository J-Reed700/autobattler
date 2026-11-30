using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class GauntletRunnerTests
{
    private static readonly ImmutableArray<EncounterDefinition> Gauntlet = GauntletEncounters.Resolve(ShippedCatalog.Instance);

    // A starter card the deck plays in some battles and not in others, so "played" cannot be told from "in the deck" by a runner that gets it wrong.
    private static readonly CardDefId SometimesPlayedCard = new("card_aegis_cleanse");

    private sealed record Fought(
        int Battles,
        int Wins,
        long Pulses,
        int BattlesPlayingCard,
        double HpLeftPercentByEncounter,
        double HpLeftPercentOneByOne,
        double HpLeftPercentByEncounterBackwards);

    [Fact]
    public void TheBaselineAddsEveryEncountersBattlesEncounterByEncounter()
    {
        const int trials = 26; // enough that the order and the grouping of the additions change the sums, which the asserts below check on the averages
        Fought fought = Fight(trials, injectedCardId: null);

        GauntletMetrics metrics = new GauntletRunner(ShippedCatalog.Instance, RealBattle.ProfileBuilder, Gauntlet)
            .RunBaseline(RealBattle.Vaelis, new TrialConditions(RealBattle.Mode, RealBattle.Depth, trials));

        // The averages only tell one order or grouping of the additions from another when the fixture makes those averages differ.
        Assert.NotEqual(fought.HpLeftPercentByEncounter / fought.Battles, fought.HpLeftPercentByEncounterBackwards / fought.Battles);
        Assert.NotEqual(fought.HpLeftPercentByEncounter / fought.Battles, fought.HpLeftPercentOneByOne / fought.Battles);
        Assert.Equal(fought.Wins * 100.0 / fought.Battles, metrics.WinRatePercent);
        Assert.Equal(fought.HpLeftPercentByEncounter / fought.Battles, metrics.AvgHpLeftPercent);
        Assert.Equal((double)fought.Pulses / fought.Battles, metrics.AvgPulses);
        Assert.Equal(0.0, metrics.InjectedCardPlayRatePercent);
    }

    [Fact]
    public void ACardInjectedIntoTheDecksIsCountedOnlyInTheBattlesThatPlayedIt()
    {
        const int trials = 8;
        Fought fought = Fight(trials, SometimesPlayedCard);

        GauntletMetrics metrics = new GauntletRunner(ShippedCatalog.Instance, RealBattle.ProfileBuilder, Gauntlet)
            .RunWithCard(RealBattle.Vaelis, new TrialConditions(RealBattle.Mode, RealBattle.Depth, trials), SometimesPlayedCard);

        Assert.InRange(fought.BattlesPlayingCard, 1, fought.Battles - 1);
        Assert.Equal(fought.BattlesPlayingCard * 100.0 / fought.Battles, metrics.InjectedCardPlayRatePercent);
    }

    /// <summary>Fights the gauntlet one battle at a time and adds up what the runner is meant to report.</summary>
    private static Fought Fight(int trials, CardDefId? injectedCardId)
    {
        int battles = 0, wins = 0, playing = 0;
        long pulses = 0;
        double byEncounter = 0.0, byEncounterBackwards = 0.0, oneByOne = 0.0;

        foreach (EncounterDefinition encounter in Gauntlet)
        {
            ProgressionProfile profile = RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, encounter.ActNumber <= 1 ? 1 : 2);
            if (injectedCardId.HasValue)
            {
                profile = profile.WithInjectedCopies(injectedCardId.Value, copies: 2);
            }

            List<BattleTrialOutcome> outcomes =
            [
                .. Enumerable.Range(1, trials).Select(seed => BotBattleRunner.Run(
                    ShippedCatalog.Instance,
                    profile.RequestFor(TrialEncounters.AtTierFloor(encounter, RealBattle.Depth), RealBattle.Vaelis.UnitDefId, RealBattle.Mode, (ulong)seed)))
            ];

            double encounterSum = 0.0;
            foreach (BattleTrialOutcome outcome in outcomes)
            {
                battles++;
                wins += outcome.Won ? 1 : 0;
                pulses += outcome.Pulses;
                playing += injectedCardId.HasValue && outcome.Telemetry.GetCardPlays(injectedCardId.Value) > 0 ? 1 : 0;
                encounterSum += outcome.HpLeftPercent;
                oneByOne += outcome.HpLeftPercent;
            }

            double backwards = outcomes.AsEnumerable().Reverse().Aggregate(0.0, (sum, o) => sum + o.HpLeftPercent);
            byEncounterBackwards += backwards;
            byEncounter += encounterSum;
        }

        return new Fought(battles, wins, pulses, playing, byEncounter, oneByOne, byEncounterBackwards);
    }
}
