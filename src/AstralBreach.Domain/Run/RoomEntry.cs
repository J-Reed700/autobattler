using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Entering a node's room: the run moves onto the node and into the room of the phase its type leads to
/// (<see cref="MapNodePhases.Entered"/>). The shop, the vault and the armory stock their offers as they are entered;
/// the shrine poses the node's event, which every shrine names (<see cref="MapContentAssignmentRule"/>).
/// </summary>
internal static class RoomEntry
{
    /// <exception cref="ArgumentOutOfRangeException">The node's type leads to no room (<see cref="MapNodePhases.LeadsToRoom"/>).</exception>
    /// <exception cref="ArgumentException">The node is a shrine that names no event.</exception>
    public static RunChange Enter(RunState state, RunContent content, MapNode node) => MapNodePhases.Entered(node.NodeType) switch
    {
        RunPhase.InBattle => Entering(state, node, BattleRoom.Entered),
        RunPhase.ForgeCamp => Entering(ForgeStock.Open(state, content), node),
        RunPhase.VoidMarket => Entering(ShopStock.Open(state, content), node),
        RunPhase.AnomalyShrine => Entering(state, node, new ShrineRoom(
            node.EventId ?? throw new ArgumentException($"Shrine node {node.Id.Value} names no event; every shrine names one.", nameof(node)))),
        RunPhase.TreasureVault => Entering(VaultCache.Open(state, content), node),
        RunPhase.ArmoryRelay => Entering(ArmoryStock.Open(state, content), node),
        var phase => throw new InvalidOperationException($"Selecting a node never enters the {phase} phase.")
    };

    private static RunChange Entering((RunState State, RunRoom Room) stocked, MapNode node) =>
        Entering(stocked.State, node, stocked.Room);

    private static RunChange Entering(RunState state, MapNode node, RunRoom room) =>
        RunChange.To(state with { Position = state.Position.Entering(node, room) });
}
