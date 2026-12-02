using System.Globalization;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>
/// Writes out everything an <see cref="ActMap"/> holds, its nodes in the order the map lists them and each node's
/// links in the order the node lists them, so a change to any value or any order shows in the golden.
/// </summary>
internal static class ActMapLines
{
    private const string None = "-";

    public static IEnumerable<string> Of(ActMap map)
    {
        yield return string.Create(CultureInfo.InvariantCulture,
            $"  map act={map.ActNumber} floors={map.TotalFloors} lanes={map.LanesPerFloor} boss={map.BossNodeId.Value} nodes={map.Nodes.Count}");
        foreach (MapNode node in map.Nodes)
        {
            yield return NodeLine(node);
        }
    }

    /// <summary>A position is written round-trip, so the line changes whenever the float does.</summary>
    private static string NodeLine(MapNode node) => string.Create(CultureInfo.InvariantCulture,
        $"  {node.Id.Value} f{node.Placement.Floor} l{node.Placement.Lane} x={node.Placement.JitterX:R} y={node.Placement.JitterY:R} {node.NodeType} {node.Modifier} " +
        $"encounter={node.EncounterId?.Value ?? None} event={node.EventId?.Value ?? None} " +
        $"next=[{string.Join(',', node.NextNodeIds.Select(static id => id.Value.ToString(CultureInfo.InvariantCulture)))}]");
}
