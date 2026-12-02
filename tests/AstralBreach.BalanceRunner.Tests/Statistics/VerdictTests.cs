using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class VerdictTests
{
    [Theory]
    [InlineData(100.0, "TOO EASY (>95%)")]
    [InlineData(95.01, "TOO EASY (>95%)")]
    [InlineData(95.0, "BALANCED")]
    [InlineData(50.0, "BALANCED")]
    [InlineData(20.0, "BALANCED")]
    [InlineData(19.99, "TOO HARD (<20%)")]
    [InlineData(0.0, "TOO HARD (<20%)")]
    public void AnEncounterIsJudgedByItsWinRate(double winRate, string expected)
    {
        Assert.Equal(expected, EncounterStatus.Classify(winRate));
    }

    [Theory]
    [InlineData(10.0, 10.0, "OK")]
    [InlineData(13.4, 10.0, "OK")]
    [InlineData(13.6, 10.0, "**OP**")]
    [InlineData(6.6, 10.0, "OK")]
    [InlineData(6.4, 10.0, "**WEAK**")]
    public void AUnitIsJudgedAgainstItsClassMedian(double score, double median, string expected)
    {
        Assert.Equal(expected, UnitEfficiency.Flag(score, median));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.0)]
    [InlineData(-3.0)]
    public void AClassWithoutAPositiveMedianHasNoBasisForComparison(double? median)
    {
        Assert.Equal("NO DATA", UnitEfficiency.Flag(5.0, median));
    }

    [Fact]
    public void AnEfficiencyScoreWeighsShieldsAndStatusesPerEnergySpent()
    {
        Assert.Equal((10.0 + (0.65 * 20.0) + (4.0 * 1.5)) / 3, UnitEfficiency.Score(10.0, 20.0, 1.5, 3), 9);
        Assert.Equal(8.0, UnitEfficiency.Score(8.0, 0.0, 0.0, 0), 9);
    }

    [Fact]
    public void ACardImpactRewardsWinsAndHpAndPenalisesLongFights()
    {
        Assert.Equal((5.0 * 2.0) + (10.0 * 0.8) - (0.5 * 12.0), CardAuditVerdict.ImpactScore(5.0, 10.0, 0.5), 9);
    }

    // Median 10, MAD 2: an impact is OP above 10 + 3.5 * 1.4826 * 2 = 20.3782.
    private static readonly ImpactPeers Peers = ImpactPeers.Of([6.0, 8.0, 10.0, 12.0, 14.0]);

    [Theory]
    [InlineData(14.9, 50.0, "**DEAD**")]
    [InlineData(10.0, 50.0, "**DEAD**")]
    [InlineData(50.0, 0.0, "**DEAD**")]
    [InlineData(50.0, -4.0, "**DEAD**")]
    [InlineData(15.0, 0.1, "OK")]
    [InlineData(50.0, 20.3, "OK")]
    [InlineData(50.0, 20.4, "**OP**")]
    public void ACardIsDeadWhenUnplayedOrNoBetterThanTheDudAndOpWhenItOutlivesItsPeers(double playRate, double impact, string expected)
    {
        Assert.Equal(expected, CardAuditVerdict.Flag(playRate, impact, Peers));
    }

    [Fact]
    public void ACardAmongPeersThatCannotBeJudgedByIsNotJudgedButStillDeadWhenDead()
    {
        ImpactPeers fewPeers = ImpactPeers.Of([1.0, 2.0, 3.0, 4.0]);
        ImpactPeers alikePeers = ImpactPeers.Of([5.0, 5.0, 5.0, 5.0, 5.0]);

        Assert.Equal("n/a", CardAuditVerdict.Flag(100.0, 500.0, fewPeers));
        Assert.Equal("n/a", CardAuditVerdict.Flag(100.0, 500.0, alikePeers));
        Assert.Equal("**DEAD**", CardAuditVerdict.Flag(100.0, 0.0, fewPeers));
        Assert.Equal("**DEAD**", CardAuditVerdict.Flag(10.0, 500.0, alikePeers));
    }
}
