using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// Run-end states the seeded run can't reach quickly, each made from the lost run's real snapshot by changing only what
/// the state needs.
/// </summary>
internal static class RunEndSnapshots
{
    // Half the hull: what the commander carries out of the made win.
    private const int HalfHullDivisor = 2;

    /// <summary>
    /// The run ended in act <paramref name="act"/>, at the same place in it: a whole act's floors more cleared for each act
    /// later, or fewer for each act earlier.
    /// </summary>
    public static RunSnapshot InAct(RunSnapshot finished, int act) => finished with
    {
        Progress = finished.Progress with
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

    /// <summary>The run pinned to a deterministic <paramref name="runId"/> for golden repeatability.</summary>
    public static RunSnapshot WithRunId(RunSnapshot finished, RunId runId) =>
        finished with { Settings = finished.Settings with { RunId = runId } };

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
        },
        PhaseState = lost.PhaseState with { VictoryCosmeticReward = trophy },
    };
}
