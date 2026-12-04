using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How the enemy scaling of a sector escalates across acts, floors and the Overclocked apex modifier.</summary>
public sealed class SectorScalingPolicyTests
{
    [Fact]
    public void ActOneFloorZeroHasNoScaling()
    {
        SectorCombatScaling act1F0 = SectorScalingPolicy.Compute(1, 0, false, SectorModifier.None, 0);

        Assert.Equal(1.0, act1F0.EnemyStats.HpMultiplier);
        Assert.Equal(1.0, act1F0.EnemyStats.DamageMultiplier);
    }

    [Fact]
    public void ALaterFloorOfActOneScalesEnemyHpUp()
    {
        SectorCombatScaling act1F0 = SectorScalingPolicy.Compute(1, 0, false, SectorModifier.None, 0);
        SectorCombatScaling act1F8 = SectorScalingPolicy.Compute(1, 8, false, SectorModifier.None, 0);

        Assert.True(act1F8.EnemyStats.HpMultiplier > act1F0.EnemyStats.HpMultiplier);
    }

    [Fact]
    public void ActTwoScalesEnemyHpDamageAndArmor()
    {
        SectorCombatScaling act2F0 = SectorScalingPolicy.Compute(2, 0, false, SectorModifier.None, 0);

        Assert.Equal(1.18, act2F0.EnemyStats.HpMultiplier, precision: 4);
        Assert.Equal(1.12, act2F0.EnemyStats.DamageMultiplier, precision: 4);
        Assert.Equal(1, act2F0.EnemyStats.BonusArmor);
    }

    [Fact]
    public void AnOverclockedActThreeApexScalesHardest()
    {
        SectorCombatScaling act3F6 = SectorScalingPolicy.Compute(3, 6, true, SectorModifier.Overclocked, 0);

        Assert.True(act3F6.EnemyStats.HpMultiplier > 1.70);
        Assert.True(act3F6.EnemyStartingShield.Flat >= 25);
        Assert.Equal(2, act3F6.EnemyStats.BonusArmor);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 3)]
    [InlineData(1, -1)]
    public void AnActBelowOneOrAFloorBelowZeroIsAFault(int act, int floor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SectorScalingPolicy.Compute(act, floor, false, SectorModifier.None, 0));
    }
}
