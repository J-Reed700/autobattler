using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Takes the golden run through a node on its way, back to the act map, as the smoke test's driver does: wins a
/// battle, leaves a market or an armory, takes a vault's salvage cache, rests at a forge, and makes a shrine's first
/// choice the run accepts.
/// </summary>
internal static class RoomPassage
{
    /// <exception cref="InvalidOperationException">The node's room can't be passed, or didn't lead back to the map.</exception>
    public static void Through(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        RunPhase phase = run.GetSnapshot().Phase;
        switch (phase)
        {
            case RunPhase.InBattle:
                RoomBattle.Win(run, meta);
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
    }

    private static void ChooseAtShrine(RunSession run)
    {
        AnomalyEventDefinition shrine = run.GetSnapshot().PhaseState.ActiveEvent
            ?? throw new InvalidOperationException("The shrine shows no event.");
        if (!Enumerable.Range(0, shrine.Choices.Count).Any(choice => run.ResolveAnomalyChoice(choice).Succeeded))
        {
            throw new InvalidOperationException($"The shrine accepted none of its {shrine.Choices.Count} choices.");
        }
    }
}
