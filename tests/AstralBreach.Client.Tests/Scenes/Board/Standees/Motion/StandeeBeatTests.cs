using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class StandeeBeatTests
{
    [Fact]
    public void AWaveRunsAtItsSpeedInTheUnitsPhase() =>
        Assert.Equal(Mathf.Sin((2.0f * 3.0f) + 0.5f), new StandeeBeat(2.0f, 0.5f).Wave(3.0f));

    [Fact]
    public void ASpinStaysWithinOneTurn() =>
        Assert.Equal(200.0f, new StandeeBeat(20.0f, 0.5f).Spin(28.0f));
}
