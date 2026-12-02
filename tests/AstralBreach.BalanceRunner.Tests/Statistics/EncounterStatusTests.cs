using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class EncounterStatusTests
{
    [Theory]
    [InlineData(95.1, "TOO EASY (>95%)")]
    [InlineData(100.0, "TOO EASY (>95%)")]
    [InlineData(95.0, "BALANCED")]
    [InlineData(50.0, "BALANCED")]
    [InlineData(20.0, "BALANCED")]
    [InlineData(19.9, "TOO HARD (<20%)")]
    [InlineData(0.0, "TOO HARD (<20%)")]
    public void AWinRateIsLabelledAgainstTheEasyAndHardThresholds(double winRatePercent, string expected)
    {
        Assert.Equal(expected, EncounterStatus.Classify(winRatePercent));
    }
}
