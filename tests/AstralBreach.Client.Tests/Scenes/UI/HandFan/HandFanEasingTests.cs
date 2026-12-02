using AstralBreach.Client.Scenes.UI.HandFan;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.HandFan;

public sealed class HandFanEasingTests
{
    [Fact]
    public void AFrameMovesTheHandOnByItsOwnLengthUpTo50Milliseconds()
    {
        Assert.Equal(1 / 60f, HandFanEasing.StepSeconds(1 / 60.0), 6);
        Assert.Equal(0.05f, HandFanEasing.StepSeconds(0.25));
    }

    [Fact]
    public void ACardCovers14TimesTheStepsShareOfTheWayButNeverMoreThanAllOfIt()
    {
        Assert.Equal(0.7f, HandFanEasing.Blend(0.05f), 5);
        Assert.Equal(1.0f, HandFanEasing.Blend(0.1f));
    }

    [Fact]
    public void ACardGlidesTowardItsPoseAndLandsOnItWithinHalfAPixel()
    {
        Assert.Equal(new Vector2(5, 10), HandFanEasing.Toward(Vector2.Zero, new Vector2(10, 20), 0.5f));
        Assert.Equal(new Vector2(10, 20), HandFanEasing.Toward(new Vector2(10.4f, 20.2f), new Vector2(10, 20), 0.5f));
    }

    [Fact]
    public void ACardTurnsTowardItsTiltTheShortWayRoundAndLandsOnItWhenClose()
    {
        Assert.Equal(0.05f, HandFanEasing.TurnToward(0.0f, 0.1f, 0.5f), 5);
        Assert.Equal(Mathf.Pi, HandFanEasing.TurnToward(3.1f, -3.1f, 0.5f), 3);
        Assert.Equal(0.1f, HandFanEasing.TurnToward(0.1005f, 0.1f, 0.5f));
    }
}
