using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

/// <summary>Finished runs and recorded standings for the run end's tests, made from the armory's sample run.</summary>
internal sealed class RunEndSamples
{
    private static readonly DateTimeOffset SampleTime = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid SampleStamp = new("d4000000-0000-4000-8000-000000000001");

    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

    /// <summary>The armory samples the runs are made from: the catalog and the commander.</summary>
    public ArmorySamples Content => _samples;

    /// <summary>
    /// A run of three acts ended in <paramref name="phase"/> during act <paramref name="actNumber"/>, having cleared 14
    /// floors and won 7 battles and 2 elites.
    /// </summary>
    public RunSnapshot Ended(RunPhase phase, int actNumber)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        RunVictoryTier tier = phase == RunPhase.Victory ? RunActs.VictoryTierFor(actNumber) : RunVictoryTier.None;
        return run with
        {
            Phase = phase,
            Commander = run.Commander with { CurrentHp = phase == RunPhase.Victory ? run.Commander.CurrentHp : 0 },
            Progress = run.Progress with { ActNumber = actNumber, FloorsCleared = 14, BattlesWon = 7, ElitesDefeated = 2, VictoryTier = tier },
        };
    }

    /// <summary>Produces a Domain-evaluated <see cref="RunStandingSnapshot"/> matching <paramref name="run"/>.</summary>
    public RunStandingSnapshot Standing(RunSnapshot run, int? rank = null)
    {
        IReadOnlyList<RunCardSnapshot> deck = run.Inventory.Deck;
        IReadOnlyList<CardDefId> deckCardIds = deck.Count > 0
            ? [.. deck.Select(static c => c.Definition.Id)]
            : run.Commander.Definition.StartingKit.DeckCardIds;

        var input = new RecordedRunInput(
            run.Settings.Seed,
            SampleStamp,
            run.Commander.Definition.Id,
            run.Settings.Mode,
            run.Settings.BreachDepth,
            new RecordedRunDetailsInput(
                new RunOutcomeSnapshot(
                    run.Phase == RunPhase.Victory,
                    run.Progress.ActNumber,
                    run.Progress.BattlesWon,
                    run.Progress.ElitesDefeated,
                    run.Progress.FloorsCleared),
                new RunPerformanceInput(
                    run.Commander.CurrentHp,
                    run.Commander.MaxHp,
                    run.Inventory.Salvage,
                    deckCardIds.Count,
                    UpgradedCards: 0,
                    EnchantedCards: 0,
                    EquippedGearCount: 0),
                new RunBuildSnapshot(
                    [.. run.Inventory.Relics.Select(static r => r.Id)],
                    deckCardIds),
                SampleTime));

        MetaProgression meta = MetaProgression.UnsavedFromRuns(_samples.Catalog, [input]);
        RunId runId = meta.GetSnapshot().RecentRuns[0].Settings.RunId;
        return meta.StandingOf(runId) with { RunId = run.Settings.RunId, LeaderboardRank = rank };
    }
}
