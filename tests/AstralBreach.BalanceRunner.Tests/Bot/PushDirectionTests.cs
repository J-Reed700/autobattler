using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class PushDirectionTests
{
    private static readonly HexCoord Origin = new(2, 2);
    private static readonly HexCoord East = new(1, 0);
    private static readonly HexCoord SouthEast = new(0, 1);

    public static TheoryData<int> DirectionIndexes => [0, 1, 2, 3, 4, 5];

    [Fact]
    public void AUnitOnThePushOriginIsPushedEast() => Assert.Equal(East, PushDirection.Away(Origin, Origin));

    [Theory]
    [MemberData(nameof(DirectionIndexes))]
    public void AUnitInLineWithTheOriginIsPushedFurtherAlongThatLine(int index)
    {
        HexCoord direction = HexCoord.Directions[index];

        Assert.Equal(direction, PushDirection.Away(Origin, Origin.Add(direction).Add(direction)));
    }

    [Fact]
    public void AUnitOffTheLinesIsPushedAlongTheLineNearestItsBearing()
    {
        // One hex east and two south-east: closer to south-east.
        HexCoord target = Origin.Add(East).Add(SouthEast).Add(SouthEast);

        Assert.Equal(SouthEast, PushDirection.Away(Origin, target));
    }

    [Fact]
    public void AUnitExactlyBetweenTwoLinesIsPushedAlongTheEarlierOneInDirectionOrder()
    {
        // One hex east and one south-east: east comes first in the direction order.
        HexCoord target = Origin.Add(East).Add(SouthEast);

        Assert.Equal(East, PushDirection.Away(Origin, target));
    }
}
