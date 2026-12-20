using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>How far the nearest of a group of units stands, and the empty group that has no nearest unit.</summary>
public sealed class NearestUnitDistanceTests
{
    private static readonly HexCoord Probe = HexCoord.FromOffset(0, 2);

    private static PositionedUnit At(int id, int col, int row) => new(new PolicyUnitBuilder(id, Faction.Enemy).Build(), HexCoord.FromOffset(col, row));

    /// <summary>Three units two, four and five hexes from <see cref="Probe"/>, the nearest at <paramref name="nearestIndex"/>.</summary>
    private static List<PositionedUnit> Group(int nearestIndex)
    {
        List<PositionedUnit> group = [At(1, 5, 2), At(2, 4, 2)];
        group.Insert(nearestIndex, At(3, 2, 2));
        return group;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TheDistanceFromAHexIsToTheNearestUnitWhereverItIsListed(int nearestIndex) =>
        Assert.Equal(2, NearestUnitDistance.From(Probe, Group(nearestIndex)));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TheDistanceFromAUnitIsToTheNearestUnitWhereverItIsListed(int nearestIndex) =>
        Assert.Equal(2, NearestUnitDistance.From(At(9, 0, 2), Group(nearestIndex)));

    [Fact]
    public void TheNearestOfNoUnitsIsAFault()
    {
        Assert.Equal("units", Assert.Throws<ArgumentException>(() => NearestUnitDistance.From(Probe, [])).ParamName);
        Assert.Equal("units", Assert.Throws<ArgumentException>(() => NearestUnitDistance.From(At(9, 0, 2), [])).ParamName);
    }
}
