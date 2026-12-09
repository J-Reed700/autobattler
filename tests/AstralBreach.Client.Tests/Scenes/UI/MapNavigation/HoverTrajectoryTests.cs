using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class HoverTrajectoryTests
{
    [Fact]
    public void AHoveredNodeOpensEveryNodeAndLaneAheadOfIt()
    {
        ChartTrajectory paths = HoverTrajectory.From(Diamond(current: null, visited: [], reachable: [1]), Id(2), enterable: false);

        Assert.Equal([Id(2), Id(4), Id(5)], paths.Nodes.Order());
        Assert.Equal([(Id(2), Id(4)), (Id(4), Id(5))], paths.Lanes.Order());
    }

    [Fact]
    public void ANodeTheCommanderCanEnterAlsoLightsTheLaneToItFromTheCommander()
    {
        ChartTrajectory paths = HoverTrajectory.From(Diamond(current: 1, visited: [1], reachable: [2, 3]), Id(3), enterable: true);

        Assert.Contains((Id(1), Id(3)), paths.Lanes);
        Assert.DoesNotContain(Id(1), paths.Nodes);
        Assert.Equal(3, paths.Lanes.Count);
    }

    [Fact]
    public void ANodeOutOfReachLightsNoLaneFromTheCommander()
    {
        ChartTrajectory paths = HoverTrajectory.From(Diamond(current: 1, visited: [1], reachable: [2, 3]), Id(4), enterable: false);

        Assert.DoesNotContain(paths.Lanes, lane => lane.From == Id(1));
    }

    [Fact]
    public void TheBossOpensNoLane()
    {
        ChartTrajectory paths = HoverTrajectory.From(Diamond(current: null, visited: [], reachable: [1]), Id(5), enterable: false);

        Assert.Equal([Id(5)], paths.Nodes);
        Assert.Empty(paths.Lanes);
    }

    [Fact]
    public void ANodeTwoLanesLeadToIsPreviewedOnce()
    {
        ChartTrajectory paths = HoverTrajectory.From(Diamond(current: null, visited: [], reachable: [1]), Id(1), enterable: false);

        Assert.Equal(5, paths.Nodes.Count);
        Assert.Equal(5, paths.Lanes.Count);
    }

    [Fact]
    public void ALaneToANodeTheMapLacksStopsThePreview()
    {
        ActMapSnapshot whole = Diamond(current: null, visited: [], reachable: [1]);
        var map = new ActMapSnapshot(
            1,
            new ActMapLayoutSnapshot(TotalFloors: 2, LanesPerFloor: 1, BossFloor: 1, VaultFloor: null, ForgeFloor: null, []),
            [Node(1, 0, 9)],
            Id(1),
            whole.Route,
            whole.BossPact);

        Assert.Throws<KeyNotFoundException>(() => HoverTrajectory.From(map, Id(1), enterable: false));
    }
}
