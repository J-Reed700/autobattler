using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>A node of an act's map: where it sits, what the player meets there, and the nodes it leads on to.</summary>
/// <param name="Id">The node's ID.</param>
/// <param name="Placement">Where the node sits on the map.</param>
/// <param name="NodeType">What kind of room the node is.</param>
/// <param name="EncounterId">The battle fought at the node; null for a node without one.</param>
/// <param name="EventId">The anomaly met at the node; null for a node without one.</param>
/// <param name="NextNodeIds">The nodes the node leads on to; empty for the act's last.</param>
/// <param name="Modifier">The sector modifier the node's battle is fought under.</param>
public sealed record MapNode(
    MapNodeId Id,
    MapNodePlacement Placement,
    MapNodeType NodeType,
    EncounterDefId? EncounterId,
    AnomalyEventDefId? EventId,
    IReadOnlyList<MapNodeId> NextNodeIds,
    SectorModifier Modifier = SectorModifier.None)
{
    /// <summary>Whether the node's sector modifier makes its battle an apex one, whose win lets the player claim both the relic and the item.</summary>
    public bool IsApex => SectorModifierRules.For(Modifier).IsApex;
}
