using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle.Movement;

public sealed class KnockbackDirectionTests
{
    private static readonly HexCoord Origin = new(2, 2);
    private static readonly HexCoord East = new(1, 0);
    private static readonly HexCoord SouthEast = new(0, 1);

    public static TheoryData<int> DirectionIndexes => [0, 1, 2, 3, 4, 5];

    [Fact]
    public void AnEnemyOnTheOriginIsPushedEast() => Assert.Equal(East, KnockbackDirection.Away(Origin, Origin, Faction.Enemy));

    [Fact]
    public void APlayerUnitOnTheOriginIsPushedWest() => Assert.Equal(new HexCoord(-1, 0), KnockbackDirection.Away(Origin, Origin, Faction.Player));

    [Theory]
    [MemberData(nameof(DirectionIndexes))]
    public void AUnitInLineWithTheOriginIsPushedFurtherAlongThatLine(int index)
    {
        HexCoord direction = HexCoord.Directions[index];

        Assert.Equal(direction, KnockbackDirection.Away(Origin, Origin.Add(direction).Add(direction), Faction.Enemy));
    }

    [Fact]
    public void AUnitOffTheLinesIsPushedAlongTheLineNearestItsBearing()
    {
        HexCoord target = Origin.Add(East).Add(SouthEast).Add(SouthEast);

        Assert.Equal(SouthEast, KnockbackDirection.Away(Origin, target, Faction.Enemy));
    }

    [Fact]
    public void AUnitExactlyBetweenTwoLinesIsPushedAlongTheEarlierOneInDirectionOrder() =>
        Assert.Equal(East, KnockbackDirection.Away(Origin, Origin.Add(East).Add(SouthEast), Faction.Enemy));
}
