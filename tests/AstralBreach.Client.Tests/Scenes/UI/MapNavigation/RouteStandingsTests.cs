using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class RouteStandingsTests
{
    [Fact]
    public void BeforeTheFirstJumpOnlyTheReachableNodesAndThoseBeyondThemAreLive()
    {
        var standings = new RouteStandings(Diamond(current: null, visited: [], reachable: [1]));

        Assert.All([1, 2, 3, 4, 5], node => Assert.True(standings.Of(Id(node)).IsInLiveSubgraph));
        Assert.True(standings.Of(Id(1)).IsReachable);
        Assert.False(standings.Of(Id(1)).IsCurrent);
    }

    [Fact]
    public void ANodeBehindTheCommanderIsVisitedButNoLongerLive()
    {
        var standings = new RouteStandings(Diamond(current: 2, visited: [1, 2], reachable: [4]));

        ChartNodeStanding passed = standings.Of(Id(1));
        ChartNodeStanding bypassed = standings.Of(Id(3));
        Assert.True(passed.IsVisited);
        Assert.False(passed.IsInLiveSubgraph);
        Assert.False(bypassed.IsVisited);
        Assert.False(bypassed.IsInLiveSubgraph);
        Assert.True(standings.Of(Id(2)).IsCurrent);
        Assert.True(standings.Of(Id(2)).IsInLiveSubgraph);
    }

    [Fact]
    public void ALaneIsTraversedWhenBothEndsAreVisited()
    {
        var standings = new RouteStandings(Diamond(current: 2, visited: [1, 2], reachable: [4]));

        Assert.True(standings.Lane(Id(1), Id(2)).IsTraversed);
        Assert.False(standings.Lane(Id(1), Id(3)).IsTraversed);
        Assert.False(standings.Lane(Id(2), Id(4)).IsTraversed);
    }

    [Fact]
    public void OnlyTheLaneFromTheCommanderToANodeItCanEnterIsImmediate()
    {
        var standings = new RouteStandings(Diamond(current: 1, visited: [1], reachable: [2, 3]));

        Assert.True(standings.Lane(Id(1), Id(2)).IsImmediateReachable);
        Assert.True(standings.Lane(Id(1), Id(3)).IsImmediateReachable);
        Assert.False(standings.Lane(Id(2), Id(4)).IsImmediateReachable);
    }

    [Fact]
    public void ALaneIsLiveWhenBothEndsAre()
    {
        var standings = new RouteStandings(Diamond(current: 2, visited: [1, 2], reachable: [4]));

        StarChartEdgeView ahead = standings.Lane(Id(4), Id(5));
        StarChartEdgeView behind = standings.Lane(Id(1), Id(3));
        Assert.True(ahead.IsInLiveSubgraph);
        Assert.False(behind.IsInLiveSubgraph);
        Assert.Equal((Id(4), Id(5)), (ahead.FromId, ahead.ToId));
    }
}
