using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The views the chart's medallions, lanes and dossier draw, made from the chart's nodes.</summary>
internal static class ChartNodeViews
{
    /// <summary>The view of <paramref name="node"/>, its status line inked from <see cref="ActMapPalette"/>.</summary>
    public static StarChartNodeView From(ChartNodeModel node)
    {
        ArgumentNullException.ThrowIfNull(node);
        MapNodeSnapshot map = node.Node;
        return new StarChartNodeView(
            new StarChartNodePlacement(map.Id, map.Placement.Floor, map.Placement.Lane, map.Placement.JitterX, map.Placement.JitterY),
            new StarChartNodeRoute(node.Standing.IsVisited, node.Standing.IsCurrent, node.Standing.IsReachable, node.Standing.IsInLiveSubgraph, map.NextNodeIds),
            new StarChartNodeCopy(node.Preview.Headline, node.Preview.Detail, node.StatusText, ActMapPalette.Status(node.Status)),
            new StarChartNodeEncounter(map.NodeType, map.Threat.Sector, node.Squad.BossName, node.Squad.BossUnitId, map.Threat.Featured, node.BossPact, node.Squad.Units));
    }
}
