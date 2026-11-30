using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record MapNode(
    MapNodeId Id,
    int Floor,
    int Lane,
    MapNodeType NodeType,
    EncounterDefId? EncounterId,
    AnomalyEventDefId? EventId,
    IReadOnlyList<MapNodeId> NextNodeIds,
    SectorModifier Modifier = SectorModifier.None,
    float JitterX = 0.0f,
    float JitterY = 0.0f);
