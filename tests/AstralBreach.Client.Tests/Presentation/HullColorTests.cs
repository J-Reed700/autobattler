using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class HullColorTests
{
    [Theory]
    [InlineData(100, 100)]
    [InlineData(36, 100)]
    public void IsGreenAboveTheLowHullShare(int currentHp, int maxHp)
    {
        Assert.Equal(AstralPalette.HpGreen, HullColor.For(currentHp, maxHp));
    }

    [Theory]
    [InlineData(35, 100)]
    [InlineData(1, 100)]
    [InlineData(0, 100)]
    public void IsRedAtOrUnderTheLowHullShare(int currentHp, int maxHp)
    {
        Assert.Equal(AstralPalette.HpRed, HullColor.For(currentHp, maxHp));
    }

    [Theory]
    [InlineData(35, 100, true)]
    [InlineData(0, 100, true)]
    [InlineData(36, 100, false)]
    [InlineData(100, 100, false)]
    public void CountsAHullAtOrUnderTheLowHullShareAsLow(int currentHp, int maxHp, bool low)
    {
        Assert.Equal(low, HullColor.IsLow(currentHp, maxHp));
    }
}
