using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class EmberTextTests
{
    [Fact]
    public void TheEmberGlyphIsTheDedicatedFlameCodepointNotTheTierStar()
    {
        Assert.Equal("\u2739", EmberText.Glyph);
        Assert.NotEqual("★", EmberText.Glyph);
        Assert.Equal("NEED ✹", EmberText.Need);
    }

    [Theory]
    [InlineData(1, "✹1", "+✹1", "✹ 1 EMBER", "+✹1 EMBER", "Ember")]
    [InlineData(0, "✹0", "+✹0", "✹ 0 EMBERS", "+✹0 EMBERS", "Embers")]
    [InlineData(3, "✹3", "+✹3", "✹ 3 EMBERS", "+✹3 EMBERS", "Embers")]
    public void FormatsEmberCostsGrantsPillsAndBadges(
        int count,
        string cost,
        string granted,
        string pill,
        string badge,
        string unit)
    {
        Assert.Equal(cost, EmberText.Cost(count));
        Assert.Equal(granted, EmberText.Granted(count));
        Assert.Equal(pill, EmberText.Pill(count));
        Assert.Equal(badge, EmberText.GrantedBadge(count));
        Assert.Equal(unit, EmberText.Unit(count));
    }
}
