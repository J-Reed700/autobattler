using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class StandeeGlideTests
{
    private const float Frame = 1.0f / 60.0f;

    private static readonly Vector3 Hex = new(6.0f, 0.0f, 0.0f);

    [Fact]
    public void AStandeeGlidesPartWayToItsHexEachFrame()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(Hex);

        glide.Advance(Frame);

        Assert.Equal(6.0f * 14.0f * Frame, glide.Base.X, 4);
    }

    [Fact]
    public void AStandeeAlmostThereArrives()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(new Vector3(0.009f, 0.0f, 0.0f));

        glide.Advance(Frame);

        Assert.Equal(new Vector3(0.009f, 0.0f, 0.0f), glide.Base);
    }

    [Fact]
    public void SettlingStandsOnTheHexAtOnce()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(Hex);

        glide.Settle();

        Assert.Equal(Hex, glide.Base);
    }

    [Fact]
    public void AHeldStandeeGlidesFasterTowardThePreviewAndLifts()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(Hex);
        glide.Hold(held: true, new Vector3(-6.0f, 0.0f, 0.0f));

        glide.Advance(Frame);

        Assert.Equal(-6.0f * 18.0f * Frame, glide.Base.X, 4);
        Assert.Equal(0.38f * 14.0f * Frame, glide.Lift, 4);
    }

    [Fact]
    public void AHeldStandeeWithNoPreviewGlidesToItsHex()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(Hex);
        glide.Hold(held: true, preview: null);

        glide.Advance(Frame);

        Assert.Equal(6.0f * 18.0f * Frame, glide.Base.X, 4);
    }

    [Fact]
    public void ALetGoStandeeForgetsThePreviewAndSettlesDown()
    {
        var glide = new StandeeGlide();
        glide.GlideTo(Hex);
        glide.Hold(held: true, new Vector3(-6.0f, 0.0f, 0.0f));
        glide.Advance(1.0f);

        glide.Hold(held: false, new Vector3(-6.0f, 0.0f, 0.0f));
        glide.Advance(1.0f);

        Assert.Equal(Hex, glide.Base);
        Assert.Equal(0.0f, glide.Lift);
    }

    [Fact]
    public void AKnockEasesBackEachFrame()
    {
        var glide = new StandeeGlide();
        glide.KnockBy(new Vector3(1.0f, 0.0f, 0.0f));

        glide.Advance(Frame);

        Assert.Equal(1.0f - (16.0f * Frame), glide.Knock.X, 4);
    }

    [Fact]
    public void ASmallKnockIsGoneInAFrame()
    {
        var glide = new StandeeGlide();
        glide.KnockBy(new Vector3(0.009f, 0.0f, 0.0f));

        glide.Advance(Frame);

        Assert.Equal(Vector3.Zero, glide.Knock);
    }

    [Fact]
    public void JumpingStandsThereAtOnceWithTheKnockGone()
    {
        var glide = new StandeeGlide();
        glide.KnockBy(new Vector3(1.0f, 0.0f, 0.0f));

        glide.JumpTo(Hex);
        glide.Advance(Frame);

        Assert.Equal(Hex, glide.Base);
        Assert.Equal(Vector3.Zero, glide.Knock);
    }
}
