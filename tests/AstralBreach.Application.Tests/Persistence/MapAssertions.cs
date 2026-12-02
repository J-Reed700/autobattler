using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Persistence;

internal static class MapAssertions
{
    public static void Equal(ActMap expected, ActMap actual)
    {
        Assert.Equal(expected.ActNumber, actual.ActNumber);
        Assert.Equal(expected.TotalFloors, actual.TotalFloors);
        Assert.Equal(expected.LanesPerFloor, actual.LanesPerFloor);
        Assert.Equal(expected.BossNodeId, actual.BossNodeId);
        Assert.Equal(expected.Nodes.Count, actual.Nodes.Count);

        // MapNode equality compares NextNodeIds by reference, so blank them with one shared list and compare edges separately.
        IReadOnlyList<MapNodeId> noEdges = [];
        for (int i = 0; i < expected.Nodes.Count; i++)
        {
            MapNode expectedNode = expected.Nodes[i];
            MapNode actualNode = actual.Nodes[i];
            Assert.Equal(expectedNode with { NextNodeIds = noEdges }, actualNode with { NextNodeIds = noEdges });
            Assert.Equal(expectedNode.NextNodeIds, actualNode.NextNodeIds);
        }
    }

    public static void Equal(ActMapSnapshot expected, ActMapSnapshot actual)
    {
        Assert.Equal(expected.ActNumber, actual.ActNumber);
        Assert.Equal(expected.TotalFloors, actual.TotalFloors);
        Assert.Equal(expected.LanesPerFloor, actual.LanesPerFloor);
        Assert.Equal(expected.BossNodeId, actual.BossNodeId);
        Assert.Equal(expected.Nodes.Count, actual.Nodes.Count);

        // As above: node equality compares NextNodeIds by reference.
        IReadOnlyList<MapNodeId> noEdges = [];
        for (int i = 0; i < expected.Nodes.Count; i++)
        {
            MapNodeSnapshot expectedNode = expected.Nodes[i];
            MapNodeSnapshot actualNode = actual.Nodes[i];
            Assert.Equal(expectedNode with { NextNodeIds = noEdges }, actualNode with { NextNodeIds = noEdges });
            Assert.Equal(expectedNode.NextNodeIds, actualNode.NextNodeIds);
        }
    }
}
