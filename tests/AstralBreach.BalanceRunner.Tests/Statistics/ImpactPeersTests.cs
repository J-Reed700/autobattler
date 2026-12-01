using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class ImpactPeersTests
{
    [Fact]
    public void TheMedianAndTheMadOfAKnownSetAreTheirDefinitions()
    {
        // Median 10; distances 4, 2, 0, 2, 4; median distance 2.
        ImpactPeers peers = ImpactPeers.Of([14.0, 6.0, 10.0, 12.0, 8.0]);

        Assert.Equal(5, peers.Count);
        Assert.Equal(10.0, peers.Median);
        Assert.Equal(2.0, peers.Mad);
        Assert.True(peers.CanJudge);
    }

    [Fact]
    public void AnEvenCountTakesTheMeanOfTheTwoMiddleValues()
    {
        // Median 4.5; distances 3.5, 1.5, 0.5, 0.5, 1.5, 3.5; median distance 1.5.
        ImpactPeers peers = ImpactPeers.Of([1.0, 3.0, 4.0, 5.0, 6.0, 8.0]);

        Assert.Equal(4.5, peers.Median);
        Assert.Equal(1.5, peers.Mad);
    }

    [Fact]
    public void ACardIsAnOutlierOnlyAboveThreePointFiveModifiedZScores()
    {
        ImpactPeers peers = ImpactPeers.Of([6.0, 8.0, 10.0, 12.0, 14.0]);
        double cutoff = 10.0 + (3.5 * 1.4826 * 2.0);

        Assert.False(peers.IsOutlierAbove(cutoff));
        Assert.True(peers.IsOutlierAbove(cutoff + 0.001));
        Assert.False(peers.IsOutlierAbove(-100.0));
    }

    [Fact]
    public void FewerThanFivePeersCannotBeJudgedBy()
    {
        ImpactPeers peers = ImpactPeers.Of([1.0, 2.0, 3.0, 100.0]);

        Assert.False(peers.CanJudge);
        Assert.False(peers.IsOutlierAbove(1000.0));
        Assert.False(ImpactPeers.Of([]).IsOutlierAbove(1000.0));
    }

    [Fact]
    public void PeersWithAMadOfZeroCannotBeJudgedBy()
    {
        ImpactPeers peers = ImpactPeers.Of([4.0, 4.0, 4.0, 4.0, 9.0]);

        Assert.Equal(0.0, peers.Mad);
        Assert.False(peers.CanJudge);
        Assert.False(peers.IsOutlierAbove(1000.0));
    }
}
