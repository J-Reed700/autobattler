using AstralBreach.Client.Scenes.UI.Battle.Callouts;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Callouts;

public sealed class CalloutMotionTests
{
    private const float FadeStart = 0.78f;

    [Fact]
    public void ACalloutPunchesInSmallAndUnseen()
    {
        Assert.Equal(new CalloutPose(0.76f, 0.0f, 0.0f), CalloutMotion.At(0.0f));
    }

    [Fact]
    public void ThePunchOvershootsFullSizeThenSettlesBack()
    {
        Assert.Equal(1.08, CalloutMotion.At(0.099f).Scale, 2);
        Assert.InRange(CalloutMotion.At(0.17f).Scale, 1.0f, 1.02f);
    }

    [Fact]
    public void TheCalloutIsFullyShownHalfwayThroughThePunch()
    {
        Assert.Equal(1.0f, CalloutMotion.At(0.09f).Alpha);
    }

    [Theory]
    [InlineData(0.18f)]
    [InlineData(0.5f)]
    [InlineData(FadeStart)]
    public void TheCalloutHoldsStillBetweenThePunchAndTheFade(float elapsed)
    {
        Assert.Equal(new CalloutPose(1.0f, 1.0f, 0.0f), CalloutMotion.At(elapsed));
    }

    [Fact]
    public void TheFadeEasesInWhileTheBannerSwellsAndRises()
    {
        CalloutPose halfway = CalloutMotion.At(FadeStart + ((CalloutMotion.Duration - FadeStart) / 2));
        CalloutPose gone = CalloutMotion.At(CalloutMotion.Duration);

        Assert.Equal((1.0075, 0.75, -2.5), (Math.Round(halfway.Scale, 4), Math.Round(halfway.Alpha, 4), Math.Round(halfway.Drift, 4)));
        Assert.Equal((1.03, 0.0, -10.0), (Math.Round(gone.Scale, 4), Math.Round(gone.Alpha, 4), Math.Round(gone.Drift, 4)));
    }
}
