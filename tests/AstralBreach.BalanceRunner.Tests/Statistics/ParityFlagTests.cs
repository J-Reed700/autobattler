using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class ParityFlagTests
{
    [Theory]
    [InlineData(0.0, 0.0, "PARITY OK")]
    [InlineData(8.0, 15.0, "PARITY OK")]
    [InlineData(-8.0, -15.0, "PARITY OK")]
    [InlineData(8.01, 0.0, "[OP COMMANDER]")]
    [InlineData(0.0, 15.01, "[OP COMMANDER]")]
    [InlineData(-8.01, 0.0, "[WEAK COMMANDER]")]
    [InlineData(0.0, -15.01, "[WEAK COMMANDER]")]
    public void TheLimitsAreStrict(double winGap, double hpGap, string expected)
    {
        Assert.Equal(expected, ParityFlag.Evaluate(winGap, hpGap));
    }

    [Fact]
    public void AnAboveLimitGapOutweighsABelowLimitOne()
    {
        Assert.Equal("[OP COMMANDER]", ParityFlag.Evaluate(9.0, -20.0));
        Assert.Equal("[OP COMMANDER]", ParityFlag.Evaluate(-9.0, 16.0));
    }
}
