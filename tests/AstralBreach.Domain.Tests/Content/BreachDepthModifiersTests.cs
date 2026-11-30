using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>The breach depths a run is played at, 0 to 5: the standard rules, then each depth adding its rule.</summary>
public sealed class BreachDepthModifiersTests
{
    [Fact]
    public void DepthZeroIsTheStandardBreach()
    {
        BreachDepthModifiers depth0 = BreachDepthModifiers.ForDepth(0);
        Assert.Equal(0, depth0.Depth);
        Assert.Equal("Standard Breach", depth0.Title);
        Assert.Equal(1.0, depth0.EnemyHpMultiplier);
        Assert.Equal(1.0, depth0.EnemyDamageMultiplier);
        Assert.Equal(1.0, depth0.ShopPriceMultiplier);
        Assert.Equal(0, depth0.StartingSalvageDelta);
        Assert.Equal(0, depth0.WavePulseReduction);
        Assert.Equal(1.0, depth0.EliteBossHpBonusMultiplier);
        Assert.Equal(1.0, depth0.EliteBossCooldownMultiplier);
        Assert.Equal(0, depth0.StartingCommanderMaxHpDelta);
        Assert.Single(depth0.ActiveRuleSummaries);
    }

    [Fact]
    public void EachDeeperDepthAddsItsRule()
    {
        BreachDepthModifiers depth1 = BreachDepthModifiers.ForDepth(1);
        Assert.Equal(1, depth1.Depth);
        Assert.Equal("Reinforced Vanguard", depth1.Title);
        Assert.Equal(1.12, depth1.EnemyHpMultiplier);
        Assert.Equal(1.0, depth1.EnemyDamageMultiplier);
        Assert.Single(depth1.ActiveRuleSummaries);

        BreachDepthModifiers depth2 = BreachDepthModifiers.ForDepth(2);
        Assert.Equal(2, depth2.Depth);
        Assert.Equal("Hardened Ordnance", depth2.Title);
        Assert.Equal(1.12, depth2.EnemyHpMultiplier);
        Assert.Equal(1.12, depth2.EnemyDamageMultiplier);
        Assert.Equal(2, depth2.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth3 = BreachDepthModifiers.ForDepth(3);
        Assert.Equal(3, depth3.Depth);
        Assert.Equal("Volatile Economy", depth3.Title);
        Assert.Equal(1.15, depth3.ShopPriceMultiplier);
        Assert.Equal(-15, depth3.StartingSalvageDelta);
        Assert.Equal(3, depth3.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth4 = BreachDepthModifiers.ForDepth(4);
        Assert.Equal(4, depth4.Depth);
        Assert.Equal("Accelerated Waves", depth4.Title);
        Assert.Equal(1, depth4.WavePulseReduction);
        Assert.Equal(4, depth4.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth5 = BreachDepthModifiers.ForDepth(5);
        Assert.Equal(5, depth5.Depth);
        Assert.Equal("Astral Singularity", depth5.Title);
        Assert.Equal(1.15, depth5.EliteBossHpBonusMultiplier);
        Assert.Equal(0.85, depth5.EliteBossCooldownMultiplier);
        Assert.Equal(-10, depth5.StartingCommanderMaxHpDelta);
        Assert.Equal(5, depth5.ActiveRuleSummaries.Count);
    }

    [Theory]
    [InlineData(BreachDepthModifiers.MinBreachDepth - 1)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth + 1)]
    public void ADepthNoRunIsPlayedAtHasNoModifiers(int depth)
    {
        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => BreachDepthModifiers.ForDepth(depth));

        Assert.Equal(depth, thrown.ActualValue);
    }
}
