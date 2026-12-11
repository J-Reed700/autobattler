using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class EncounterReadoutOverflowTests
{
    [Theory]
    [InlineData(120f, 0f, false)]
    [InlineData(120f, -10f, false)]
    [InlineData(199f, 199f, false)]
    [InlineData(150f, 310f, false)]
    [InlineData(200f, 199f, true)]
    [InlineData(470f, 199f, true)]
    public void OverflowsOnlyWhenLaidOutAndContentExceedsViewport(float contentWidth, float availableWidth, bool expected) =>
        Assert.Equal(expected, EncounterReadoutOverflow.Overflows(contentWidth, availableWidth));
}
