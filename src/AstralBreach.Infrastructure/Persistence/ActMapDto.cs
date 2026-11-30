using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Save-file shape of an <see cref="ActMap"/>, persisted so a resumed run keeps the map it was played on.
/// </summary>
internal sealed class ActMapDto
{
    public required int ActNumber { get; init; }
    public required int TotalFloors { get; init; }
    public required int LanesPerFloor { get; init; }
    public required MapNodeId BossNodeId { get; init; }
    public required IReadOnlyList<MapNodeDto> Nodes { get; init; }

    public static ActMapDto FromDomain(ActMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return new ActMapDto
        {
            ActNumber = map.ActNumber,
            TotalFloors = map.TotalFloors,
            LanesPerFloor = map.LanesPerFloor,
            BossNodeId = map.BossNodeId,
            Nodes = map.Nodes.Select(MapNodeDto.FromDomain).ToList()
        };
    }

    /// <summary>
    /// Rebuilds the Domain map. <see cref="ActMap"/> validates IDs and the boss node; edges are checked here
    /// because a dangling edge would otherwise only fail later, mid-run, when the player reaches it.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The node list contains a null entry, or an edge points at a node that isn't in the map.
    /// </exception>
    /// <exception cref="ArgumentException">The map violates an <see cref="ActMap"/> invariant.</exception>
    public ActMap ToDomain()
    {
        List<MapNode> nodes = SaveDtoLists.ToDomain(Nodes, static dto => dto.ToDomain(), "map nodes");
        var knownIds = nodes.Select(static n => n.Id).ToHashSet();
        foreach (MapNode node in nodes)
        {
            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                if (!knownIds.Contains(nextId))
                {
                    throw new InvalidDataException($"Map node {node.Id} links to missing node {nextId}.");
                }
            }
        }

        return new ActMap(ActNumber, TotalFloors, LanesPerFloor, nodes, BossNodeId);
    }
}
