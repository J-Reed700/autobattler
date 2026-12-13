using AstralBreach.Client.Scenes.Board.Geometry;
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

    [Fact]
    public void AStandeeTurnsToFaceAPointToEitherSideOfIt()
    {
        var leftAndDown = new Vector3(-0.8f, 0.0f, 1.4f);
        var rightAndUp = new Vector3(0.8f, 0.0f, -1.4f);

        Assert.Equal(StandeeFacing.Left, StandeeFacing.Right.Toward(leftAndDown));
        Assert.Equal(StandeeFacing.Left, StandeeFacing.Left.Toward(leftAndDown));
        Assert.Equal(StandeeFacing.Right, StandeeFacing.Left.Toward(rightAndUp));
        Assert.Equal(StandeeFacing.Right, StandeeFacing.Right.Toward(rightAndUp));
    }

    [Fact]
    public void AFoeOnAnyNeighbouringHexLiesToOneSideAndTurnsTheStandee()
    {
        var here = new HexCoord(4, 3);
        foreach (HexCoord neighbour in here.GetNeighbors())
        {
            Vector3 offset = Board.FloorOf(neighbour) - Board.FloorOf(here);

            Assert.Equal(StandeeFacing.Right.Toward(offset), StandeeFacing.Left.Toward(offset));
        }
    }

    [Fact]
    public void AFoeStraightUpOrDownTheBoardLeavesTheStandeeFacingAsItWas()
    {
        Vector3 down = Board.FloorOf(new HexCoord(2, 4)) - Board.FloorOf(new HexCoord(3, 2));
        var nearlyDown = new Vector3(0.05f, 0.0f, 2.0f);

        Assert.Equal(0.0f, down.X, 4);
        Assert.Equal(StandeeFacing.Right, StandeeFacing.Right.Toward(down));
        Assert.Equal(StandeeFacing.Left, StandeeFacing.Left.Toward(down));
        Assert.Equal(StandeeFacing.Right, StandeeFacing.Right.Toward(-nearlyDown));
        Assert.Equal(StandeeFacing.Left, StandeeFacing.Left.Toward(nearlyDown));
    }

    private static BoardSpace Board => BoardGeometry.Standard;
}
