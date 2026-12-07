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
        return new StarChartNodeView
        {
            Id = map.Id, Floor = map.Placement.Floor, Lane = map.Placement.Lane, NodeType = map.NodeType, Sector = map.Threat.Sector,
            JitterX = map.Placement.JitterX, JitterY = map.Placement.JitterY, IsVisited = node.Standing.IsVisited, IsCurrent = node.Standing.IsCurrent,
            IsReachable = node.Standing.IsReachable, IsInLiveSubgraph = node.Standing.IsInLiveSubgraph, NextNodeIds = map.NextNodeIds,
            Headline = node.Preview.Headline, Detail = node.Preview.Detail, StatusText = node.StatusText, StatusColor = ActMapPalette.Status(node.Status),
            BossDisplayName = node.Squad.BossName, BossUnitDefId = node.Squad.BossUnitId, FeaturedUnitDefId = node.Squad.FeaturedUnitId,
            FeaturedUnitStage = map.FeaturedUnitStage, CanAwaken = map.CanAwaken, SquadUnitDefIds = node.Squad.Units
        };
    }
}
