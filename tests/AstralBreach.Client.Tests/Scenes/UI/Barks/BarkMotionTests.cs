using AstralBreach.Client.Scenes.UI.Barks;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkMotionTests
{
    private const int Places = 4;

    [Fact]
    public void AToastStartsUnseenItsSlideDistanceTowardItsSide()
    {
        Assert.Equal(new BarkPose(0.0f, 28.0f), BarkMotion.At(0.0f, isRightAligned: true));
        Assert.Equal(new BarkPose(0.0f, -28.0f), BarkMotion.At(0.0f, isRightAligned: false));
        Assert.Equal(28.0f, BarkMotion.StartOffset(isRightAligned: true));
        Assert.Equal(-28.0f, BarkMotion.StartOffset(isRightAligned: false));
    }

    [Fact]
    public void ItSlidesInAsItFadesUpEasingOut()
    {
        BarkPose pose = BarkMotion.At(0.12f, isRightAligned: true);

        Assert.Equal(0.875, pose.Alpha, Places);
        Assert.Equal(3.5, pose.SlideX, Places);
    }

    [Fact]
    public void ItHoldsInPlaceFullySeen() => Assert.Equal(new BarkPose(1.0f, 0.0f), BarkMotion.At(1.5f, isRightAligned: false));

    [Fact]
    public void ItDriftsBackOutAsItFadesEasingIn()
    {
        BarkPose pose = BarkMotion.At(3.0f, isRightAligned: false);

        Assert.Equal(0.75, pose.Alpha, Places);
        Assert.Equal(-3.15, pose.SlideX, Places);
    }
}
