using System.Collections.Concurrent;
using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// What the sweep's saves and runs reached, so the sweep can assert its own reach: a restore rule that wrongly refuses a
/// state is only caught if some save holds that state. Safe to record from many runs at once.
/// </summary>
internal sealed class SweepReach
{
    /// <summary>
    /// Every phase a saved run can be in on each type of node, or on none: a run starting an act stands on no node, and a
    /// run is back on the map from every room but the boss's (see the restore's phase rules).
    /// </summary>
    public static readonly ImmutableArray<string> LegalPhasesOnNodes =
    [
        PhaseOn(RunPhase.MapNavigation, null),
        .. new[]
        {
            MapNodeType.Skirmish, MapNodeType.Elite, MapNodeType.ForgeCamp, MapNodeType.VoidMarket,
            MapNodeType.AnomalyShrine, MapNodeType.TreasureVault, MapNodeType.ArmoryRelay,
        }.Select(static node => PhaseOn(RunPhase.MapNavigation, node)),
        PhaseOn(RunPhase.InBattle, MapNodeType.Skirmish),
        PhaseOn(RunPhase.InBattle, MapNodeType.Elite),
        PhaseOn(RunPhase.InBattle, MapNodeType.Boss),
        PhaseOn(RunPhase.BattleReward, MapNodeType.Skirmish),
        PhaseOn(RunPhase.BattleReward, MapNodeType.Elite),
        PhaseOn(RunPhase.ForgeCamp, MapNodeType.ForgeCamp),
        PhaseOn(RunPhase.VoidMarket, MapNodeType.VoidMarket),
        PhaseOn(RunPhase.AnomalyShrine, MapNodeType.AnomalyShrine),
        PhaseOn(RunPhase.TreasureVault, MapNodeType.TreasureVault),
        PhaseOn(RunPhase.ArmoryRelay, MapNodeType.ArmoryRelay),
        PhaseOn(RunPhase.ActTransition, MapNodeType.Boss),
    ];

    /// <summary>
    /// The states a rule is likeliest to refuse by mistake, because they sit at an edge of the play code: each act
    /// transition, each kind of battle reward, and the two ways a run ends, which the meta save then records.
    /// </summary>
    public static readonly ImmutableArray<string> Milestones =
    [
        TransitionOutOfAct(1),
        TransitionOutOfAct(2),
        Reward(apex: false, bothSpoilsClaimed: false),
        Reward(apex: true, bothSpoilsClaimed: false),
        Reward(apex: true, bothSpoilsClaimed: true),
        DefeatInFirstFight,
        Victory,
    ];

    private const string DefeatInFirstFight = "a run lost in its first fight";
    private const string Victory = "a run won";

    private readonly ConcurrentDictionary<string, int> _phasesOnNodes = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, int> _milestones = new(StringComparer.Ordinal);
    private int _runSaves;
    private int _metaSaves;

    public int RunSaves => _runSaves;

    public int MetaSaves => _metaSaves;

    public IEnumerable<string> PhasesOnNodes => _phasesOnNodes.Keys.Order(StringComparer.Ordinal);

    public IEnumerable<string> MissingMilestones => Milestones.Except(_milestones.Keys, StringComparer.Ordinal);

    /// <summary>Notes the state of a run whose save restored.</summary>
    public void RunSaveRestored(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        Interlocked.Increment(ref _runSaves);
        MapNodeType? node = run.Map.Route.CurrentNodeId is { } id ? run.Map.GetNode(id).NodeType : null;
        Count(_phasesOnNodes, PhaseOn(run.Phase, node));
        if (run.Phase == RunPhase.ActTransition)
        {
            Count(_milestones, TransitionOutOfAct(run.Progress.ActNumber));
        }

        if (run.PhaseState.PendingReward is { } reward)
        {
            bool bothClaimed = reward.MajorSpoils is { Relic.Claimed: true, Item.Claimed: true };
            Count(_milestones, Reward(reward.MajorSpoils.Offer == MajorSpoilsOffer.Both, bothClaimed));
        }
    }

    /// <summary>Notes how a run ended.</summary>
    public void RunEnded(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.Phase == RunPhase.Victory)
        {
            Count(_milestones, Victory);
        }
        else if (run.Progress.BattlesWon == 0)
        {
            Count(_milestones, DefeatInFirstFight);
        }
    }

    public void MetaSaveRestored() => Interlocked.Increment(ref _metaSaves);

    /// <summary>How many saves held each phase on each type of node, and how often each milestone was reached.</summary>
    public string Describe() => string.Join(
        Environment.NewLine,
        _phasesOnNodes.Concat(_milestones)
            .OrderBy(static reached => reached.Key, StringComparer.Ordinal)
            .Select(static reached => $"{reached.Value,6}  {reached.Key}"));

    private static string PhaseOn(RunPhase phase, MapNodeType? node) => $"{phase} on {node?.ToString() ?? "no node"}";

    private static string TransitionOutOfAct(int act) => $"the transition out of Act {act}";

    private static string Reward(bool apex, bool bothSpoilsClaimed) =>
        $"{(apex ? "an apex" : "a normal")} reward{(bothSpoilsClaimed ? " with both major spoils claimed" : "")}";

    private static void Count(ConcurrentDictionary<string, int> reached, string state) =>
        reached.AddOrUpdate(state, 1, static (_, count) => count + 1);
}
