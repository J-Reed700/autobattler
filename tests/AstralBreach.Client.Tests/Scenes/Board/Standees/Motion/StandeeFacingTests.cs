using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class StandeeFacingTests
{
    [Fact]
    public void APlayersUnitIsPlacedFacingRightAcrossTheBoardAndAnEnemyLeft()
    {
        Assert.Equal(StandeeFacing.Right, StandeeFacing.Of(Faction.Player));
        Assert.Equal(StandeeFacing.Left, StandeeFacing.Of(Faction.Enemy));
    }

    [Fact]
    public void AFactionWithNoSideOfTheBoardFacesNoWay() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => StandeeFacing.Of((Faction)7));

    [Fact]
    public void AStandeeFacingRightFacesAlongTheBoardToTheRightAndOneFacingLeftToTheLeft()
    {
        Assert.Equal((true, Vector3.Right), (StandeeFacing.Right.FacesRight, StandeeFacing.Right.Direction));
        Assert.Equal((false, Vector3.Left), (StandeeFacing.Left.FacesRight, StandeeFacing.Left.Direction));
    }
}
