using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The map between rooms: once per act it probes the loadout and route commands, then it equips whatever the stash
/// holds and travels on. Travel picks the least-visited kind of room (node type and sector modifier together) so
/// every run spreads across all of them, as far as staying alive allows.
/// </summary>
internal sealed class MapVisit(ExplorationContext context)
{
    private readonly Dictionary<(MapNodeType, SectorModifier), int> _roomVisits = [];
    private readonly LoadoutProbes _loadout = new(context);
    private int _probedAct;

    public void Play(RunSnapshot snapshot)
    {
        if (_probedAct != snapshot.Progress.ActNumber)
        {
            _probedAct = snapshot.Progress.ActNumber;
            ProbeAct(snapshot);
            return;
        }

        if (!_loadout.EquipFromStash(snapshot))
        {
            Travel(snapshot);
        }
    }

    private void ProbeAct(RunSnapshot snapshot)
    {
        if (snapshot.Progress.ActNumber == 1)
        {
            ProbeModes(snapshot.Settings.Mode);
        }

        MapNodeId boss = snapshot.Map.BossNodeId;
        context.Recorder.Refused($"travel {boss.Value} (boss, not yet reachable)", RunOperationError.NodeNotReachable,
            s => s.SelectMapNode(boss));
        _loadout.ProbeRefusals(snapshot);
        _loadout.UnequipOne(snapshot);
    }

    private void ProbeModes(BattleModeKind mode)
    {
        const BattleModeKind undefined = (BattleModeKind)99;
        BattleModeKind other = mode == BattleModeKind.TacticalClash ? BattleModeKind.RealtimeBlitz : BattleModeKind.TacticalClash;
        context.Recorder.Refused($"set mode {undefined}", RunOperationError.UnknownBattleMode, s => s.SetMode(undefined));
        context.Recorder.Do($"set mode {other}", s => s.SetMode(other));
        context.Recorder.Do($"set mode {mode}", s => s.SetMode(mode));
    }

    private void Travel(RunSnapshot snapshot)
    {
        // The battle autopilot plays poorly, so a run steers clear of elites while it is hurt or hasn't yet won a couple
        // of battles in the act, and heads for a forge when hurt; otherwise it goes where it has been least.
        bool hurt = snapshot.Commander.CurrentHp * 100 < snapshot.Commander.MaxHp * 60;
        bool green = snapshot.Progress.BattlesWon < 2 * snapshot.Progress.ActNumber;
        MapNodeSnapshot next = snapshot.Map.Route.ReachableNodeIds
            .Select(snapshot.Map.GetNode)
            .OrderBy(n => n.NodeType == MapNodeType.Elite && (hurt || green))
            .ThenBy(n => !(hurt && n.NodeType == MapNodeType.ForgeCamp))
            .ThenBy(n => _roomVisits.GetValueOrDefault((n.NodeType, n.Threat.Modifier)))
            .ThenBy(n => n.Id.Value)
            .First();
        (MapNodeType, SectorModifier) room = (next.NodeType, next.Threat.Modifier);
        _roomVisits[room] = _roomVisits.GetValueOrDefault(room) + 1;
        context.Recorder.Do($"travel {next.Id.Value} ({next.NodeType} {next.Threat.Modifier})", s => s.SelectMapNode(next.Id));
    }
}
