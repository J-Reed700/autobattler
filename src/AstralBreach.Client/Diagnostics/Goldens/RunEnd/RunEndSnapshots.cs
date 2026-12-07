using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// Run-end states the seeded run can't reach quickly, each made from the lost run's real snapshot by changing only what
/// the state needs, and evaluated cleanly through <see cref="MetaProgression.UnsavedFromRuns"/>.
/// </summary>
internal static class RunEndSnapshots
{
    private const int HalfHullDivisor = 2;
    private static readonly DateTimeOffset GoldenCompletedAt = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// The run ended in act <paramref name="act"/>, at the same place in it when later, or fallen in Act 1's opening encounter.
    /// </summary>
    public static RunSnapshot InAct(RunSnapshot finished, int act) => finished with
    {
        Progress = act < finished.Progress.ActNumber
            ? finished.Progress with { ActNumber = act, FloorsCleared = 0, BattlesWon = 0, ElitesDefeated = 0 }
            : finished.Progress with
            {
                ActNumber = act,
                FloorsCleared = finished.Progress.FloorsCleared + ((act - finished.Progress.ActNumber) * finished.Map.TotalFloors),
            },
    };

    /// <summary>The run ended holding no relic.</summary>
    public static RunSnapshot NoRelics(RunSnapshot finished) => finished with { Inventory = finished.Inventory with { Relics = [] } };

    /// <summary>The run ended holding only its first relic.</summary>
    public static RunSnapshot OneRelic(RunSnapshot finished) =>
        finished with { Inventory = finished.Inventory with { Relics = [.. finished.Inventory.Relics.Take(1)] } };

    /// <summary>The run played in Real-Time Blitz.</summary>
    public static RunSnapshot Blitz(RunSnapshot finished) =>
        finished with { Settings = finished.Settings with { Mode = BattleModeKind.RealtimeBlitz } };

    /// <summary>The run played at Breach Depth <paramref name="depth"/>.</summary>
    public static RunSnapshot AtDepth(RunSnapshot finished, int depth) =>
        finished with { Settings = finished.Settings with { BreachDepth = depth } };

    /// <summary>
    /// The lost run won instead: every floor of every act cleared, the last with half the hull left, and
    /// <paramref name="trophy"/>, if any, awarded for it.
    /// </summary>
    public static RunSnapshot Won(RunSnapshot lost, CosmeticDefId? trophy) => lost with
    {
        Phase = RunPhase.Victory,
        Commander = lost.Commander with { CurrentHp = lost.Commander.MaxHp / HalfHullDivisor },
        Progress = lost.Progress with
        {
            ActNumber = lost.Progress.TotalActs,
            FloorsCleared = lost.Progress.TotalActs * lost.Map.TotalFloors,
            VictoryTier = RunVictoryTier.VoidAscendant,
        },
        PhaseState = lost.PhaseState with { VictoryCosmeticReward = trophy },
    };

    /// <summary>
    /// Pins <paramref name="run"/>'s ID deterministically from <paramref name="stamp"/> and evaluates its Domain score
    /// using Domain-computed forge/gear counts from <paramref name="basePerformance"/>.
    /// </summary>
    public static (RunSnapshot PinnedRun, RunStandingSnapshot Standing) ResolveStanding(
        RunSnapshot run,
        RunPerformanceSnapshot basePerformance,
        IContentCatalog catalog,
        Guid stamp)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(basePerformance);
        ArgumentNullException.ThrowIfNull(catalog);

        var input = new RecordedRunInput(
            run.Settings.Seed,
            stamp,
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
                    run.Inventory.Deck.Count,
                    basePerformance.UpgradedCards,
                    basePerformance.EnchantedCards,
                    basePerformance.EquippedGearCount),
                new RunBuildSnapshot(
                    [.. run.Inventory.Relics.Select(static r => r.Id)],
                    [.. run.Inventory.Deck.Select(static c => c.Definition.Id)]),
                GoldenCompletedAt));

        MetaProgression progression = MetaProgression.UnsavedFromRuns(catalog, [input]);
        RunId runId = progression.GetSnapshot().RecentRuns[0].Settings.RunId;
        return (run with { Settings = run.Settings with { RunId = runId } }, progression.StandingOf(runId));
    }
}
