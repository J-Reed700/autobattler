using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Choosing the next node on the map: only a node reachable from the current one, and only from the map.</summary>
internal static class NodeSelection
{
    public static RunChange Select(RunState state, RunContent content, MapNodeId nodeId)
    {
        RunPosition position = state.Position;
        if (position.Phase != RunPhase.MapNavigation)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        MapNode? node = position.Map.GetReachableNodes(position.CurrentNodeId).FirstOrDefault(reachable => reachable.Id == nodeId);
        return node is null
            ? RunChange.Refused(RunOperationError.NodeNotReachable)
            : RoomEntry.Enter(state, content, node);
    }
}
