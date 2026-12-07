using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI;

public sealed class StarChartLayoutSolverTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void ComputePositionsWithOneOrZeroLanesProducesFiniteCoordinates(int lanesPerFloor)
    {
        IReadOnlyList<StarChartNodeView> nodes =
        [
            Node(1, 0, MapNodeType.Skirmish),
            Node(2, 1, MapNodeType.Boss),
        ];

        Dictionary<MapNodeId, Vector2> positions = StarChartLayoutSolver.ComputePositions(nodes, totalFloors: 2, lanesPerFloor, new Vector2(1280f, 720f));

        Assert.Equal(2, positions.Count);
        foreach (Vector2 pos in positions.Values)
        {
            Assert.True(float.IsFinite(pos.X));
            Assert.True(float.IsFinite(pos.Y));
        }
    }

    private static StarChartNodeView Node(int id, int floor, MapNodeType type) => new()
    {
        Id = new MapNodeId(id),
        Floor = floor,
        Lane = 0,
        NodeType = type,
        Sector = SectorModifierRules.For(SectorModifier.None),
        JitterX = 0f,
        JitterY = 0f,
        IsVisited = false,
        IsCurrent = false,
        IsReachable = false,
        IsInLiveSubgraph = true,
        NextNodeIds = [],
        Headline = "Test",
        Detail = "Details",
        StatusText = "LOCKED",
        StatusColor = Colors.White,
        FeaturedUnitStage = PromotionStage.Base,
        CanAwaken = false,
        SquadUnitDefIds = [],
    };
}
