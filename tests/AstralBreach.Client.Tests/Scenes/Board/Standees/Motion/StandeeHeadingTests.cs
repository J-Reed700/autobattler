using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class StandeeHeadingTests
{
    [Fact]
    public void AHeadingRunsLevelAlongTheWayToGo()
    {
        Vector3 heading = StandeeHeading.Along(new Vector3(3.0f, 5.0f, 4.0f), enemy: false);

        Assert.Equal(0.6f, heading.X, 5);
        Assert.Equal(0.0f, heading.Y);
        Assert.Equal(0.8f, heading.Z, 5);
    }

    [Fact]
    public void AShortWayIsStillAWayToGo() =>
        Assert.Equal(Vector3.Right, StandeeHeading.Along(new Vector3(0.04f, 0.0f, 0.0f), enemy: true));

    [Fact]
    public void WithNoLevelWayToGoAnEnemyHeadsLeftAndAnyOtherStandeeRight()
    {
        Assert.Equal(Vector3.Left, StandeeHeading.Along(new Vector3(0.03f, 9.0f, 0.0f), enemy: true));
        Assert.Equal(Vector3.Right, StandeeHeading.Along(Vector3.Zero, enemy: false));
    }
}
