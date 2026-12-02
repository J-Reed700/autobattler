using AstralBreach.Client.Scenes.UI.Barks;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkSlotLayoutTests
{
    [Fact]
    public void TheCommandersSlotSitsUpperLeftClearOfTheLeftPanel() =>
        Assert.Equal(new BarkSlotBox(0.0f, 196.0f, 544.0f, 64.0f, 138.0f), BarkSlotLayout.For(isRightAligned: false));

    [Fact]
    public void TheBosssSlotSitsUpperRightClearOfTheRightPanel() =>
        Assert.Equal(new BarkSlotBox(1.0f, -668.0f, -320.0f, 64.0f, 138.0f), BarkSlotLayout.For(isRightAligned: true));

    [Fact]
    public void ARightAlignedToastRestsAgainstItsSlotsRightEdge()
    {
        Assert.Equal(48.0f, BarkSlotLayout.RestingX(348.0f, 300.0f, isRightAligned: true));
        Assert.Equal(0.0f, BarkSlotLayout.RestingX(348.0f, 400.0f, isRightAligned: true));
    }

    [Fact]
    public void ALeftAlignedToastRestsAgainstItsSlotsLeftEdge() =>
        Assert.Equal(0.0f, BarkSlotLayout.RestingX(348.0f, 300.0f, isRightAligned: false));
}
