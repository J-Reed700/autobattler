using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardCostTextTests
{
    [Theory]
    [InlineData(2, false, 0, "2")]
    [InlineData(0, false, 0, "0")]
    [InlineData(0, true, 0, "X")]
    [InlineData(0, true, 1, "X+1")]
    public void WritesTheCostASnapshotCarries(int effectiveCost, bool isXCost, int xBonus, string expected)
    {
        Assert.Equal(expected, CardCostText.For(new EnergyCostSnapshot(effectiveCost, isXCost, xBonus)));
    }
}
