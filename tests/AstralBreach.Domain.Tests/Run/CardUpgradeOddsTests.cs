using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class CardUpgradeOddsTests
{
    [Fact]
    public void ZeroChanceNeverUpgradesAndDrawsNothingFromRng()
    {
        var rolled = new DeterministicRng(0x1234UL);
        var untouched = new DeterministicRng(0x1234UL);

        int level = CardUpgradeOdds.RollLevel(0.0, rolled);

        Assert.Equal(0, level);
        Assert.Equal(untouched.NextDouble(), rolled.NextDouble());
    }

    [Fact]
    public void CertainChanceAlwaysUpgradesAndDrawsNothingFromRng()
    {
        var rolled = new DeterministicRng(0x5678UL);
        var untouched = new DeterministicRng(0x5678UL);

        int level = CardUpgradeOdds.RollLevel(1.0, rolled);

        Assert.Equal(CardUpgradeLevel.Upgraded, level);
        Assert.Equal(untouched.NextDouble(), rolled.NextDouble());
    }

    [Fact]
    public void RewardAndShopRollsFollowTheirActChances()
    {
        var actOneRng = new DeterministicRng(1UL);
        Assert.Equal(0, CardUpgradeOdds.RollForReward(1, actOneRng));
        Assert.Equal(0, CardUpgradeOdds.RollForShop(1, actOneRng));

        const int trials = 400;
        const int tolerance = 50;
        int rewardUpgraded = 0;
        int shopUpgraded = 0;
        var rewardRng = new DeterministicRng(42UL);
        var shopRng = new DeterministicRng(42UL);
        for (int i = 0; i < trials; i++)
        {
            if (CardUpgradeOdds.RollForReward(4, rewardRng) == CardUpgradeLevel.Upgraded)
            {
                rewardUpgraded++;
            }

            if (CardUpgradeOdds.RollForShop(4, shopRng) == CardUpgradeLevel.Upgraded)
            {
                shopUpgraded++;
            }
        }

        int expectedReward = (int)Math.Round(trials * CardUpgradeOdds.ForReward(4));
        int expectedShop = (int)Math.Round(trials * CardUpgradeOdds.ForShop(4));
        Assert.InRange(rewardUpgraded, expectedReward - tolerance, expectedReward + tolerance);
        Assert.InRange(shopUpgraded, expectedShop - tolerance, expectedShop + tolerance);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    [InlineData(double.NaN)]
    public void OutOfRangeChanceThrowsLoudly(double chance) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CardUpgradeOdds.RollLevel(chance, new DeterministicRng(1UL)));

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void UnknownActThrowsLoudly(int actNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CardUpgradeOdds.RollForReward(actNumber, new DeterministicRng(1UL)));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardUpgradeOdds.RollForShop(actNumber, new DeterministicRng(1UL)));
    }
}
