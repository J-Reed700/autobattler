using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class ChartMapperTests
{
    private readonly ActMapSamples _samples = new();

    private ChartModel Chart(ActMapSnapshot map, ulong seed = 7) =>
        ChartMapper.Map(new ActMapSource(
            _samples.On(map) with { Settings = _samples.Run.Settings with { Seed = seed } },
            _samples.Catalog),
            CommanderCosmeticLook.Empty);

    [Fact]
    public void EveryNodeOfTheMapIsOnTheChartInTheMapsOrder()
    {
        ChartModel chart = Chart(Diamond(current: null, visited: [], reachable: [1]));

        Assert.Equal([1, 2, 3, 4, 5], chart.Nodes.Select(node => node.Node.Id.Value));
    }

    [Fact]
    public void EveryLinkOfTheMapIsALaneInTheMapsOrder()
    {
        ChartModel chart = Chart(Diamond(current: null, visited: [], reachable: [1]));

        Assert.Equal(
            [(1, 2), (1, 3), (2, 4), (3, 4), (4, 5)],
            chart.Edges.Select(edge => (edge.FromId.Value, edge.ToId.Value)));
    }

    [Fact]
    public void ANodesStatusFollowsWhereItStandsOnTheRoute()
    {
        ChartModel chart = Chart(Diamond(current: 2, visited: [1, 2], reachable: [4]));

        Assert.Equal(
            [ChartNodeStatus.Cleared, ChartNodeStatus.Current, ChartNodeStatus.Locked, ChartNodeStatus.Enterable, ChartNodeStatus.Locked],
            chart.Nodes.Select(node => node.Status));
        Assert.Equal(
            ["CLEARED ✓", "CURRENT POSITION", "LOCKED", "ENTER SECTOR →", "LOCKED"],
            chart.Nodes.Select(node => node.StatusText));
    }

    [Fact]
    public void ANodeTheCommanderCanEnterReadsEnterableWhateverElseItIs()
    {
        ChartModel chart = Chart(Diamond(current: 1, visited: [1], reachable: [1, 2]));

        Assert.Equal(ChartNodeStatus.Enterable, chart.Nodes[0].Status);
    }

    [Fact]
    public void TheFloorsAreTheCommandersAndTheOnesItCanEnter()
    {
        ChartModel chart = Chart(Diamond(current: 1, visited: [1], reachable: [2, 3]));

        Assert.Equal(0, chart.Floors.Current);
        Assert.Equal([1], chart.Floors.Reachable);
    }

    [Fact]
    public void BeforeTheFirstJumpNoFloorIsTheCommanders()
    {
        ChartModel chart = Chart(Diamond(current: null, visited: [], reachable: [1]));

        Assert.Equal(-1, chart.Floors.Current);
        Assert.Equal([0], chart.Floors.Reachable);
        Assert.Null(chart.Pin.Node);
    }

    [Fact]
    public void ThePinIsTheCommanderOnTheSectorTheyStandOn()
    {
        ChartModel chart = Chart(Diamond(current: 3, visited: [1, 3], reachable: [4]));

        Assert.Equal(Id(3), chart.Pin.Node);
        Assert.Equal(_samples.Run.Commander.Definition.UnitDefId, chart.Pin.Commander);
    }

    [Fact]
    public void TheSeedIsCutToANonNegativeInt()
    {
        Assert.Equal(5, Chart(Diamond(null, [], [1]), seed: 0xFFFF_FFFF_8000_0005UL).SeedHash);
        Assert.Equal(int.MaxValue, Chart(Diamond(null, [], [1]), seed: 0x7FFF_FFFFUL).SeedHash);
    }

    [Fact]
    public void ACommanderOnANodeTheMapLacksStopsTheChart()
    {
        ActMapSnapshot map = Diamond(current: 99, visited: [], reachable: []);

        Assert.Throws<KeyNotFoundException>(() => Chart(map));
    }

    [Fact]
    public void TheChartKeepsTheMapAndTheRunsAct()
    {
        ActMapSnapshot map = Diamond(null, [], [1]);
        RunSnapshot run = _samples.On(map) with { Progress = _samples.Run.Progress with { ActNumber = 3 } };

        ChartModel chart = ChartMapper.Map(new ActMapSource(run, _samples.Catalog), CommanderCosmeticLook.Empty);

        Assert.Equal(3, chart.ActNumber);
        Assert.Same(map, chart.Map);
    }

    [Fact]
    public void ANodesPreviewAndSquadAreMappedFromItsEncounter()
    {
        RunSnapshot run = _samples.Run;
        MapNodeSnapshot fight = run.Map.Nodes.First(node => node.EncounterId is not null);

        ChartNodeModel node = ChartMapper.Map(_samples.Source, CommanderCosmeticLook.Empty).Nodes.First(candidate => candidate.Node.Id == fight.Id);

        Assert.Equal(SectorPreviewMapper.Map(fight, _samples.Source), node.Preview);
        Assert.NotEmpty(node.Squad.Units);
    }
}
