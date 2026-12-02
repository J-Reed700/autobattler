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
    float JitterY = 0.0f)
{
    /// <summary>An Overclocked node is an apex: winning its battle lets the player claim both the relic and the item.</summary>
    public bool IsApex => Modifier == SectorModifier.Overclocked;
}
