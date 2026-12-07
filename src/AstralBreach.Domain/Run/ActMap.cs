using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Immutable branching Act map DAG supporting deterministic traversal and O(1) node lookup.
/// </summary>
public sealed class ActMap
{
    private readonly List<MapNode> _nodes;
    private readonly Dictionary<MapNodeId, MapNode> _nodesById;

    public ActMap(int actNumber, int totalFloors, int lanesPerFloor, IReadOnlyList<MapNode> nodes, MapNodeId bossNodeId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalFloors);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lanesPerFloor);
        ArgumentNullException.ThrowIfNull(nodes);

        ActNumber = actNumber;
        TotalFloors = totalFloors;
        LanesPerFloor = lanesPerFloor;
        BossNodeId = bossNodeId;

        _nodes = new List<MapNode>(nodes.Count);
        _nodesById = new Dictionary<MapNodeId, MapNode>(nodes.Count);

        for (int i = 0; i < nodes.Count; i++)
        {
            MapNode node = nodes[i] ?? throw new ArgumentException("Nodes collection cannot contain null elements.", nameof(nodes));
            if (!_nodesById.TryAdd(node.Id, node))
            {
                throw new ArgumentException($"Duplicate map node ID '{node.Id}' in Act {actNumber}.", nameof(nodes));
            }

            _nodes.Add(node);
        }

        if (!_nodesById.ContainsKey(bossNodeId))
        {
            throw new ArgumentException($"Boss node ID '{bossNodeId}' does not exist in nodes.", nameof(bossNodeId));
        }
    }

    public int ActNumber { get; }
    public int TotalFloors { get; }
    public int LanesPerFloor { get; }
    public IReadOnlyList<MapNode> Nodes => _nodes.AsReadOnly();
    public MapNodeId BossNodeId { get; }

    public MapNode GetNode(MapNodeId id)
    {
        if (!_nodesById.TryGetValue(id, out MapNode? node))
        {
            throw new KeyNotFoundException($"Map node '{id}' was not found in Act {ActNumber}.");
        }

        return node;
    }

    public MapNode? TryGetNode(MapNodeId id)
    {
        return _nodesById.TryGetValue(id, out MapNode? node) ? node : null;
    }

    public IReadOnlyList<MapNode> GetFloorNodes(int floor)
    {
        if (floor < 0 || floor >= TotalFloors)
        {
            return [];
        }

        var result = new List<MapNode>(LanesPerFloor);
        for (int i = 0; i < _nodes.Count; i++)
        {
            MapNode node = _nodes[i];
            if (node.Placement.Floor == floor)
            {
                result.Add(node);
            }
        }

        result.Sort(static (a, b) => a.Placement.Lane.CompareTo(b.Placement.Lane));
        return result;
    }

    public IReadOnlyList<MapNode> GetStartingNodes() => GetFloorNodes(0);

    public IReadOnlyList<MapNode> GetReachableNodes(MapNodeId? currentNodeId)
    {
        if (!currentNodeId.HasValue)
        {
            return GetStartingNodes();
        }

        MapNode current = GetNode(currentNodeId.Value);
        if (current.NextNodeIds.Count == 0)
        {
            return [];
        }

        var reachable = new List<MapNode>(current.NextNodeIds.Count);
        for (int i = 0; i < current.NextNodeIds.Count; i++)
        {
            reachable.Add(GetNode(current.NextNodeIds[i]));
        }

        reachable.Sort(static (a, b) => a.Placement.Lane.CompareTo(b.Placement.Lane));
        return reachable;
    }

    /// <summary>Returns a new map with <paramref name="nodeId"/> carrying <paramref name="modifier"/>.</summary>
    /// <exception cref="KeyNotFoundException"><paramref name="nodeId"/> is not on this map.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="modifier"/> is not a defined sector modifier.</exception>
    public ActMap WithNodeModifier(MapNodeId nodeId, SectorModifier modifier)
    {
        _ = SectorModifierRules.For(modifier);
        _ = GetNode(nodeId);
        List<MapNode> updated = [.. _nodes.Select(node => node.Id == nodeId ? node with { Modifier = modifier } : node)];
        return new ActMap(ActNumber, TotalFloors, LanesPerFloor, updated, BossNodeId);
    }
}
