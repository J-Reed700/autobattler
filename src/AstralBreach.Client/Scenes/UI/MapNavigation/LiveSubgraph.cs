using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The part of an act map still ahead of the commander: its own node, the nodes it can enter next, and every node a lane
/// leads to from those.
/// </summary>
internal static class LiveSubgraph
{
    /// <summary>
    /// The nodes of <paramref name="map"/> ahead of a commander standing on <paramref name="current"/> (null before the
    /// first jump) who can enter <paramref name="reachable"/> next.
    /// </summary>
    public static HashSet<MapNodeId> Of(ActMapSnapshot map, MapNodeId? current, IEnumerable<MapNodeId> reachable)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(reachable);
        var live = new HashSet<MapNodeId>();
        var queue = new Queue<MapNodeId>();
        if (current.HasValue)
        {
            live.Add(current.Value);
        }

        foreach (MapNodeId id in reachable)
        {
            if (live.Add(id))
            {
                queue.Enqueue(id);
            }
        }

        while (queue.Count > 0)
        {
            MapNodeSnapshot? node = map.TryGetNode(queue.Dequeue());
            if (node is null)
            {
                continue;
            }

            foreach (MapNodeId next in node.NextNodeIds)
            {
                if (live.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return live;
    }
}
