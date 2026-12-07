using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Takes the golden run through a node on its way, back to the act map, as the smoke test's driver does: wins a
/// battle, leaves a market or an armory, takes a vault's salvage cache, rests at a forge, and makes a shrine's first
/// survivable choice the run accepts. It also walks the run on through such nodes to its next battle.
/// </summary>
internal static class RoomPassage
{
    // A battle comes within a few nodes on any route; this many means the walk went wrong.
    private const int MaxNodesToBattle = 8;

    /// <exception cref="InvalidOperationException">The node's room can't be passed, or didn't lead back to the map.</exception>
    public static void Through(RunSession run, MetaProgression meta)
    {
        if (!TryThrough(run, meta))
        {
            throw new InvalidOperationException("The golden run's battle ended in Defeat.");
        }
    }

    /// <summary>Attempts to pass the current room back to the map; returns false if an active battle ends in non-victory.</summary>
    public static bool TryThrough(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        RunPhase phase = run.GetSnapshot().Phase;
        switch (phase)
        {
            case RunPhase.InBattle:
                if (!RoomBattle.TryWin(run, meta))
                {
                    return false;
                }
                break;
            case RunPhase.VoidMarket:
                RoomRequire.Succeeded(run.LeaveShop(), "leaving the market");
                break;
            case RunPhase.ArmoryRelay:
                RoomRequire.Succeeded(run.LeaveArmoryRelay(), "leaving the armory");
                break;
            case RunPhase.TreasureVault:
                RoomRequire.Succeeded(run.ClaimVaultSalvageCache(), "taking the vault's salvage cache");
                break;
            case RunPhase.ForgeCamp:
                RoomRequire.Succeeded(run.UseForgeRest(), "resting at the forge");
                break;
            case RunPhase.AnomalyShrine:
                ChooseAtShrine(run);
                break;
            default:
                throw new InvalidOperationException($"The golden run can't pass a node that opened {phase}.");
        }

        RunPhase after = run.GetSnapshot().Phase;
        if (after != RunPhase.MapNavigation)
        {
            throw new InvalidOperationException($"Passing a {phase} node left the golden run in {after}, not on the map.");
        }

        return true;
    }

    /// <summary>
    /// Walks the run on towards a skirmish, passing the rooms on the way, until a node opens a battle, and returns that
    /// battle.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run met no battle, or a room on the way couldn't be passed.</exception>
    public static BattleSession ToNextBattle(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        for (int nodes = 0; nodes < MaxNodesToBattle; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.Skirmish);
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            if (run.ActiveBattle is { } battle)
            {
                return battle;
            }

            Through(run, meta);
        }

        throw new InvalidOperationException($"The run met no battle in {MaxNodesToBattle} nodes.");
    }

    private static void ChooseAtShrine(RunSession run)
    {
        RunSnapshot snapshot = run.GetSnapshot();
        AnomalyEventDefinition shrine = snapshot.PhaseState.ActiveEvent
            ?? throw new InvalidOperationException("The shrine shows no event.");
        int currentHp = snapshot.Commander.CurrentHp;
        IEnumerable<int> choices = Enumerable.Range(0, shrine.Choices.Count)
            .OrderBy(i => currentHp + shrine.Choices[i].Resources.HpDelta <= 0);
        if (!choices.Any(choice => run.ResolveAnomalyChoice(choice).Succeeded))
        {
            throw new InvalidOperationException($"The shrine accepted none of its {shrine.Choices.Count} choices.");
        }
    }
}
