using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.TestSupport;

/// <summary>Map navigation helpers shared by Application and Client test setups.</summary>
public static class ActMapRoutes
{
    /// <summary>A route to <paramref name="room"/>: one node a floor from floor 0, each linking to the next.</summary>
    public static List<MapNodeId> RouteTo(ActMap map, MapNode room)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(room);
        var route = new List<MapNodeId> { room.Id };
        for (MapNode node = room; node.Placement.Floor > 0;)
        {
            node = map.Nodes.First(parent => parent.NextNodeIds.Contains(node.Id));
            route.Insert(0, node.Id);
        }

        return route;
    }
}
