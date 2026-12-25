using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Scaling;

namespace AstralBreach.Application.Tests;

public sealed class EnemyScalingMapperTests
{
    [Theory]
    [InlineData(1.0, 1.0, 0, 0)]
    [InlineData(1.25, 1.15, 25, 15)]
    [InlineData(1.015, 1.025, 1, 2)]
    public void RoundsMultipliersIntoBonusPercentages(double hpMultiplier, double damageMultiplier, int expectedHp, int expectedDamage)
    {
        var scaling = new EnemyStatScaling(hpMultiplier, damageMultiplier, BonusArmor: 0, BonusHaste: 0.0, EliteBossCooldownMultiplier: 1.0);

        Assert.Equal(new EnemyScalingSnapshot(expectedHp, expectedDamage), EnemyScalingMapper.From(scaling));
    }
}
