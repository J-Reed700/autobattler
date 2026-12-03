using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat;

/// <summary>
/// When an execute ends a unit: its health, as a share of its maximum health, is at or below the threshold, or half
/// of it for a boss. The execute action and a unit's execute threshold on its hits both follow it.
/// </summary>
public static class ExecuteRule
{
    /// <summary>A boss is the fight an encounter builds to, so an execute must bring it twice as low before it ends it.</summary>
    public const double BossThresholdShare = 0.5;

    public static bool Executes(Unit target, double healthThreshold)
    {
        if (target.Stats.MaxHp <= 0)
        {
            return false;
        }

        double threshold = target.IsBoss ? healthThreshold * BossThresholdShare : healthThreshold;
        return (double)target.CurrentHp / target.Stats.MaxHp <= threshold;
    }
}
