using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Deck;

/// <summary>
/// Takes a golden run on to its next forge, passing the rooms on the way as the room goldens pass them, and upgrades the
/// deck's first card there, so the deck viewer shows an upgraded card from the run itself.
/// </summary>
internal static class ForgeStop
{
    // The trophy walk's run meets its forge at the third node; this many means the route changed.
    private const int MaxNodes = 6;

    /// <exception cref="InvalidOperationException">The run met no forge on its way, or the forge refused the upgrade.</exception>
    public static void UpgradeFirstCard(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(meta);
        for (int nodes = 0; nodes < MaxNodes; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.ForgeCamp);
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            RunSnapshot room = run.GetSnapshot();
            if (room.Phase == RunPhase.ForgeCamp)
            {
                RoomRequire.Succeeded(run.UseForgeUpgrade(room.Inventory.Deck[0].RunCardId), "upgrading the deck's first card at the forge");
                return;
            }

            RoomPassage.Through(run, meta);
        }

        throw new InvalidOperationException($"The run met no forge in {MaxNodes} nodes.");
    }
}
