using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Scaling;

namespace AstralBreach.Application.Services;

/// <summary>Converts Domain enemy stat scaling multipliers into rounded bonus percentages for battle and map snapshots.</summary>
internal static class EnemyScalingMapper
{
    public static EnemyScalingSnapshot From(EnemyStatScaling scaling)
    {
        ArgumentNullException.ThrowIfNull(scaling);
        return new EnemyScalingSnapshot(
            HpBonusPercent: (int)Math.Round((scaling.HpMultiplier - 1.0) * 100.0),
            DamageBonusPercent: (int)Math.Round((scaling.DamageMultiplier - 1.0) * 100.0));
    }
}
