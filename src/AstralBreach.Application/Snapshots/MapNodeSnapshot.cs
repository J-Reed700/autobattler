using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>One node of the act map; a battle node has an encounter, an anomaly shrine an event.</summary>
public sealed record MapNodeSnapshot(
    MapNodeId Id,
    MapNodeType NodeType,
    MapNodePlacementSnapshot Placement,
    IReadOnlyList<MapNodeId> NextNodeIds,
    EncounterDefId? EncounterId,
    AnomalyEventDefId? EventId,
    SectorThreatSnapshot Threat);
