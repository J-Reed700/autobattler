using System.Collections.Concurrent;
using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class GauntletRunnerTests
{
    private static readonly ImmutableArray<EncounterDefinition> Gauntlet = GauntletEncounters.Resolve(ShippedContent.Catalog);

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

        GauntletMetrics metrics = new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, Gauntlet, battles.Fight)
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

        GauntletMetrics metrics = new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, Gauntlet, battles.Fight)
            .RunWithCard(RealBattle.Vaelis, Conditions, ScriptedBattles.PlayedCard);

        Assert.InRange(playing, 1, ScriptedBattles.Trials - 1);
        Assert.Equal(playing * 100.0 / ScriptedBattles.Trials, metrics.InjectedCardPlayRatePercent);
    }

    [Fact]
    public void TheRealBattleIsFoughtWhenNoneIsGiven()
    {
        ImmutableArray<EncounterDefinition> one = [Gauntlet[0]];

        GauntletMetrics metrics = new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, one)
            .RunBaseline(RealBattle.Vaelis, new TrialConditions(RealBattle.Mode, RealBattle.Depth, 2));

        Assert.True(metrics.AvgPulses > 0);
    }

    [Fact]
    public void ForTheSameSeedTheBaselineAndTheCardsDecksHaveTheSameSizeAndDifferOnlyInTheInjectedSlots()
    {
        const int InjectedSlots = 2;
        var card = new CardDefId("card_arm_solar_aura_core");
        var oneTrial = new TrialConditions(RealBattle.Mode, RealBattle.Depth, trials: 1);

        List<BattleRunRequest> baseline = Fought(runner => runner.RunBaseline(RealBattle.Vaelis, oneTrial));
        List<BattleRunRequest> injected = Fought(runner => runner.RunWithCard(RealBattle.Vaelis, oneTrial, card));

        Assert.Equal(Gauntlet.Length, baseline.Count);
        Assert.Equal(baseline.Count, injected.Count);
        for (int i = 0; i < baseline.Count; i++)
        {
            Assert.Equal(baseline[i].Seed, injected[i].Seed);
            Assert.Equal(baseline[i].Deck.Count, injected[i].Deck.Count);

            int shared = baseline[i].Deck.Count - InjectedSlots;
            Assert.Equal(baseline[i].Deck.Take(shared), injected[i].Deck.Take(shared));
            Assert.All(baseline[i].Deck.Skip(shared), c => Assert.Equal(DudCardCatalog.Dud.Id, c.CardId));
            Assert.All(injected[i].Deck.Skip(shared), c => Assert.Equal(card, c.CardId));
        }
    }

    [Fact]
    public void TheBaselinesDudCopiesAreDealtButNeverPlayed()
    {
        var oneTrial = new TrialConditions(RealBattle.Mode, RealBattle.Depth, trials: 1);
        int dealt = 0;
        int played = 0;

        new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, Gauntlet, (catalog, request) =>
        {
            BattleTrialOutcome outcome = BotBattleRunner.Run(catalog, request);
            Interlocked.Add(ref dealt, request.Deck.Count(c => c.CardId == DudCardCatalog.Dud.Id));
            Interlocked.Add(ref played, outcome.Telemetry.GetCardPlays(DudCardCatalog.Dud.Id));
            return outcome;
        }).RunBaseline(RealBattle.Vaelis, oneTrial);

        Assert.True(dealt > 0);
        Assert.Equal(0, played);
    }

    private static List<BattleRunRequest> Fought(Action<GauntletRunner> run)
    {
        var requests = new ConcurrentQueue<BattleRunRequest>();
        run(new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, Gauntlet, (catalog, request) =>
        {
            requests.Enqueue(request);
            return BotBattleRunner.Run(catalog, request);
        }));
        return [.. requests];
    }

    [Fact]
    public void TheDudCannotReplaceACardTheContentAlreadyHas()
    {
        var withDud = new DudCardCatalog(ShippedContent.Catalog);

        Assert.Throws<InvalidOperationException>(() => new DudCardCatalog(withDud));
    }

    [Fact]
    public void EmptyGauntletEncountersAreRefused()
    {
        Assert.Throws<ArgumentException>(() => new GauntletRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder, []));
    }
}
