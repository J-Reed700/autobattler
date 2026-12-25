using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// The golden run's way across the act map to the first room of one kind: each step takes a reachable node from which
/// such a room can still be reached, the room itself first, then a skirmish, then any other room but an elite, and the
/// lowest node ID among equals, so the walk is the same on every run.
/// </summary>
internal static class RoomRoute
{
    /// <exception cref="InvalidOperationException">No reachable node leads to a <paramref name="room"/>.</exception>
    public static MapNodeId Next(ActMapSnapshot map, MapNodeType room)
    {
        ArgumentNullException.ThrowIfNull(map);
        var leads = new Dictionary<MapNodeId, bool>();
        return map.Route.ReachableNodeIds
            .Where(id => Leads(map, id, room, leads))
            .OrderBy(id => Rank(map.GetNode(id).NodeType, room))
            .ThenBy(id => id)
            .Cast<MapNodeId?>()
            .FirstOrDefault()
            ?? throw new InvalidOperationException($"No reachable node of act {map.ActNumber} leads to a {room}.");
    }

    private static bool Leads(ActMapSnapshot map, MapNodeId id, MapNodeType room, Dictionary<MapNodeId, bool> leads)
    {
        if (!leads.TryGetValue(id, out bool found))
        {
            MapNodeSnapshot node = map.GetNode(id);
            found = node.NodeType == room || node.NextNodeIds.Any(next => Leads(map, next, room, leads));
            leads.Add(id, found);
        }

        return found;
    }

    private static int Rank(MapNodeType type, MapNodeType room) => type switch
    {
        _ when type == room => 0,
        MapNodeType.Skirmish => 1,
        MapNodeType.ForgeCamp or MapNodeType.VoidMarket or MapNodeType.AnomalyShrine
            or MapNodeType.TreasureVault or MapNodeType.ArmoryRelay or MapNodeType.Boss => 2,
        MapNodeType.Elite => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported map node type.")
    };
}
