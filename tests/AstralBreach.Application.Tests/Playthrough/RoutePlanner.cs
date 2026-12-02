using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>Plans routes through an act's map, from a first-floor node to its boss.</summary>
internal static class RoutePlanner
{
    /// <summary>The shortest route from any first-floor node to the boss, or an empty route if the boss can't be reached.</summary>
    public static List<MapNodeId> FindAnyPathToBoss(ActMapSnapshot map)
    {
        var queue = new Queue<(MapNodeId NodeId, List<MapNodeId> Path)>();
        foreach (MapNodeSnapshot start in map.Nodes.Where(static n => n.Placement.Floor == 0))
        {
            queue.Enqueue((start.Id, [start.Id]));
        }

        while (queue.Count > 0)
        {
            (MapNodeId nodeId, List<MapNodeId> path) = queue.Dequeue();
            MapNodeSnapshot node = map.GetNode(nodeId);
            if (node.NodeType == MapNodeType.Boss)
            {
                return path;
            }

            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                queue.Enqueue((nextId, [.. path, nextId]));
            }
        }

        return [];
    }

    /// <summary>
    /// The shortest route to the boss that passes an Anomaly Shrine, a Void Market and a Forge Camp, or an empty route if
    /// the map has none.
    /// </summary>
    public static List<MapNodeId> FindPathVisitingNodeTypes(ActMap map)
    {
        var queue = new Queue<(MapNodeId NodeId, List<MapNodeId> Path, RoomKindsSeen Seen)>();
        foreach (MapNode start in map.GetStartingNodes())
        {
            queue.Enqueue((start.Id, [start.Id], default(RoomKindsSeen).After(start.NodeType)));
        }

        while (queue.Count > 0)
        {
            (MapNodeId nodeId, List<MapNodeId> path, RoomKindsSeen seen) = queue.Dequeue();
            MapNode node = map.GetNode(nodeId);
            if (node.NodeType == MapNodeType.Boss)
            {
                if (seen.All)
                {
                    return path;
                }

                continue;
            }

            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                queue.Enqueue((nextId, [.. path, nextId], seen.After(map.GetNode(nextId).NodeType)));
            }
        }

        return [];
    }

    /// <summary>The room kinds a route has passed that a full-run route has to cover.</summary>
    private readonly record struct RoomKindsSeen(bool Shrine, bool Market, bool Forge)
    {
        public bool All => Shrine && Market && Forge;

        public RoomKindsSeen After(MapNodeType nodeType) =>
            new(
                Shrine || nodeType == MapNodeType.AnomalyShrine,
                Market || nodeType == MapNodeType.VoidMarket,
                Forge || nodeType == MapNodeType.ForgeCamp);
    }
}
