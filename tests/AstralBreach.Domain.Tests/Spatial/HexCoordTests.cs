using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Spatial;

public sealed class HexCoordTests
{
    [Fact]
    public void FromOffsetAndToOffsetRoundTripAcrossEntire7x6Grid()
    {
        for (int row = 0; row < BattlefieldGrid.DefaultRows; row++)
        {
            for (int col = 0; col < BattlefieldGrid.DefaultColumns; col++)
            {
                HexCoord coord = HexCoord.FromOffset(col, row);
                (int roundTripCol, int roundTripRow) = coord.ToOffset();

                Assert.Equal(col, roundTripCol);
                Assert.Equal(row, roundTripRow);
                Assert.Equal(0, coord.Q + coord.R + coord.S);
            }
        }
    }

    [Fact]
    public void DistanceToSatisfiesCubeMetricInvariants()
    {
        var origin = new HexCoord(0, 0);
        Assert.Equal(0, origin.DistanceTo(origin));

        var east = new HexCoord(3, 0);
        var diagonal = new HexCoord(2, -3);

        Assert.Equal(3, origin.DistanceTo(east));
        Assert.Equal(east.DistanceTo(origin), origin.DistanceTo(east));
        Assert.Equal(3, origin.DistanceTo(diagonal));
        Assert.Equal(diagonal.DistanceTo(origin), origin.DistanceTo(diagonal));
        Assert.Equal(4, east.DistanceTo(diagonal));
    }

    [Fact]
    public void GetNeighborsReturnsSixUniqueNeighborsAtDistanceOne()
    {
        var center = new HexCoord(2, -1);
        List<HexCoord> neighbors = center.GetNeighbors().ToList();

        Assert.Equal(6, neighbors.Count);
        Assert.Equal(6, neighbors.Distinct().Count());
        Assert.All(neighbors, n => Assert.Equal(1, center.DistanceTo(n)));

        foreach (HexCoord delta in HexCoord.Directions)
        {
            Assert.Contains(center.Add(delta), neighbors);
        }
    }

    [Fact]
    public void GetLineToSameHexReturnsSingleElement()
    {
        var hex = new HexCoord(1, 2);
        IReadOnlyList<HexCoord> line = hex.GetLineTo(hex);

        HexCoord single = Assert.Single(line);
        Assert.Equal(hex, single);
    }

    [Theory]
    [InlineData(0, 0, 5, 2)]
    [InlineData(0, 5, 6, 0)]
    [InlineData(1, 1, 1, 5)]
    [InlineData(0, 0, 3, -3)]
    public void GetLineToPreservesEndpointsContinuityAndLength(int startCol, int startRow, int endCol, int endRow)
    {
        HexCoord start = HexCoord.FromOffset(startCol, startRow);
        HexCoord target = HexCoord.FromOffset(endCol, endRow);

        IReadOnlyList<HexCoord> line = start.GetLineTo(target);

        Assert.Equal(start.DistanceTo(target) + 1, line.Count);
        Assert.Equal(start, line[0]);
        Assert.Equal(target, line[^1]);

        for (int i = 1; i < line.Count; i++)
        {
            Assert.Equal(1, line[i - 1].DistanceTo(line[i]));
        }
    }

    [Fact]
    public void CompareToIsDeterministicAndOrdersByRThenQ()
    {
        HexCoord[] sampleA =
        [
            new(2, 1),
            new(-1, 0),
            new(0, -1),
            new(3, 0),
            new(1, -1),
            new(0, 1)
        ];

        HexCoord[] sampleB = sampleA.Reverse().ToArray();

        Array.Sort(sampleA);
        Array.Sort(sampleB);

        Assert.Equal(sampleA, sampleB);
        HexCoord[] expected =
        [
            new(0, -1),
            new(1, -1),
            new(-1, 0),
            new(3, 0),
            new(0, 1),
            new(2, 1)
        ];
        Assert.Equal(expected, sampleA);
    }
}
