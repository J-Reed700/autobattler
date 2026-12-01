using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The paths a hovered node opens on the act map, for the chart to preview.</summary>
internal static class HoverTrajectory
{
    /// <summary>
    /// The paths <paramref name="hovered"/> opens on <paramref name="map"/>: every node and lane ahead of it, and the
    /// commander's lane to it when the commander can enter it next (<paramref name="enterable"/>).
    /// </summary>
    public static ChartTrajectory From(ActMapSnapshot map, MapNodeId hovered, bool enterable)
    {
        ArgumentNullException.ThrowIfNull(map);
        var nodes = new HashSet<MapNodeId> { hovered };
        var lanes = new HashSet<(MapNodeId From, MapNodeId To)>();
        var queue = new Queue<MapNodeId>();
        queue.Enqueue(hovered);

        if (map.Route.CurrentNodeId is { } current && enterable)
        {
            lanes.Add((current, hovered));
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
                lanes.Add((node.Id, next));
                if (nodes.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return new ChartTrajectory(nodes, lanes);
    }
}
