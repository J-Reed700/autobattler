using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Scaling;

/// <summary>
/// Deterministic scaling policy governing Act/Floor enemy progression, Sector Hazards,
/// Overclocked Apex Elites, and Breach Depth ascension stacking.
/// </summary>
public static class SectorScalingPolicy
{
    /// <summary>What an act adds to every enemy: health and damage multipliers, armor and haste.</summary>
    private readonly record struct ActScaling(double HpMultiplier, double DamageMultiplier, int BonusArmor, double BonusHaste);

    /// <summary>Intra-act sector depth escalation: what each floor adds to enemy health and damage.</summary>
    private const double FloorHpStep = 0.015;

    private const double FloorDamageStep = 0.012;

    /// <exception cref="ArgumentOutOfRangeException">The act is outside Acts 1–5 or the floor is negative.</exception>
    public static SectorCombatScaling Compute(
        int actNumber,
        int floorIndex,
        bool isEliteOrBoss,
        SectorModifier modifier,
        int breachDepth)
    {
        ActScaling act = ScalingForAct(actNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(floorIndex);
        BreachEnemyModifiers depthEnemies = BreachDepthModifiers.ForDepth(breachDepth).Enemies;
        double floorHp = 1.0 + (floorIndex * FloorHpStep);
        double floorDmg = 1.0 + (floorIndex * FloorDamageStep);

        SectorCombatEffect effect = SectorModifierRules.For(modifier).Combat;

        double totalHp = act.HpMultiplier * floorHp * effect.HpMultiplier * depthEnemies.HpMultiplier *
                         depthEnemies.EliteBossHpBonusFor(isEliteOrBoss);
        double totalDmg = act.DamageMultiplier * floorDmg * effect.DamageMultiplier * depthEnemies.DamageMultiplier;

        return new SectorCombatScaling(
            EnemyStats: new EnemyStatScaling(
                HpMultiplier: Math.Round(totalHp, 4),
                DamageMultiplier: Math.Round(totalDmg, 4),
                BonusArmor: act.BonusArmor,
                BonusHaste: act.BonusHaste,
                EliteBossCooldownMultiplier: depthEnemies.EliteBossCooldownFor(isEliteOrBoss)),
            EnemyStartingShield: new EnemyStartingShield(Flat: effect.EnemyShield.FlatIn(actNumber), Percent: effect.EnemyShield.MaxHpFraction),
            PlayerOffenseMultiplier: effect.PlayerOffenseMultiplier,
            PulseStartManaBonus: effect.PulseManaBonus,
            OpeningFrontlineStasis: effect.OpeningStasis);
    }

    // Act-level power jump calibrated for 3E/4E Champion pacing, Boss Relic power spikes, Act 4 Mythic Breach, and Act 5 Void Dimension.
    private static ActScaling ScalingForAct(int actNumber) => actNumber switch
    {
        1 => new(1.00, 1.00, 0, 0.00),
        2 => new(1.18, 1.12, 1, 0.03),
        3 => new(1.36, 1.25, 2, 0.06),
        4 => new(1.54, 1.38, 3, 0.09),
        5 => new(1.74, 1.52, 4, 0.12),
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no combat scaling.")
    };
}
