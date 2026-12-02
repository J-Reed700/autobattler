using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// Save-file shape of one <see cref="MapNode"/>. Kept separate from the Domain record so Domain refactors
/// don't silently change the save format.
/// </summary>
internal sealed class MapNodeDto
{
    public required MapNodeId Id { get; init; }
    public required int Floor { get; init; }
    public required int Lane { get; init; }
    public required MapNodeType NodeType { get; init; }
    public required EncounterDefId? EncounterId { get; init; }
    public required AnomalyEventDefId? EventId { get; init; }
    public required IReadOnlyList<MapNodeId> NextNodeIds { get; init; }
    public required SectorModifier Modifier { get; init; }
    public required float JitterX { get; init; }
    public required float JitterY { get; init; }

    public static MapNodeDto FromDomain(MapNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return new MapNodeDto
        {
            Id = node.Id,
            Floor = node.Placement.Floor,
            Lane = node.Placement.Lane,
            NodeType = node.NodeType,
            EncounterId = node.EncounterId,
            EventId = node.EventId,
            NextNodeIds = [.. node.NextNodeIds],
            Modifier = node.Modifier,
            JitterX = node.Placement.JitterX,
            JitterY = node.Placement.JitterY
        };
    }

    public MapNode ToDomain() => new(
        Id,
        new MapNodePlacement(Floor, Lane, JitterX, JitterY),
        NodeType,
        EncounterId,
        EventId,
        [.. NextNodeIds],
        Modifier);
}
