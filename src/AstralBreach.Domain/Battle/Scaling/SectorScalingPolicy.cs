using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Scaling;

/// <summary>
/// Deterministic scaling policy governing Act/Floor enemy progression, Sector Hazards,
/// Overclocked Apex Elites, and Breach Depth ascension stacking.
/// </summary>
public static class SectorScalingPolicy
{
    public static SectorCombatScaling Compute(
        int actNumber,
        int floorIndex,
        bool isEliteOrBoss,
        SectorModifier modifier,
        int breachDepth)
    {
        int clampedAct = Math.Max(1, actNumber);
        int clampedFloor = Math.Max(0, floorIndex);
        BreachEnemyModifiers depthEnemies = BreachDepthModifiers.ForDepth(breachDepth).Enemies;

        // Act-level power jump calibrated for 3E/4E Champion pacing and Boss Relic (+1 Energy / +Draw) power spikes.
        (double actHp, double actDmg, int actArmor, double actHaste) = clampedAct switch
        {
            1 => (1.00, 1.00, 0, 0.00),
            2 => (1.18, 1.12, 1, 0.03),
            _ => (1.36, 1.25, 2, 0.06)
        };

        // Smooth intra-Act sector depth escalation across floors 0..11.
        double floorHp = 1.0 + (clampedFloor * 0.015);
        double floorDmg = 1.0 + (clampedFloor * 0.012);

        SectorCombatEffect effect = SectorModifierRules.For(modifier).Combat;

        double totalHp = actHp * floorHp * effect.HpMultiplier * depthEnemies.HpMultiplier *
                         depthEnemies.EliteBossHpBonusFor(isEliteOrBoss);
        double totalDmg = actDmg * floorDmg * effect.DamageMultiplier * depthEnemies.DamageMultiplier;

        return new SectorCombatScaling(
            EnemyStats: new EnemyStatScaling(
                HpMultiplier: Math.Round(totalHp, 4),
                DamageMultiplier: Math.Round(totalDmg, 4),
                BonusArmor: actArmor,
                BonusHaste: actHaste,
                EliteBossCooldownMultiplier: depthEnemies.EliteBossCooldownFor(isEliteOrBoss)),
            EnemyStartingShield: new EnemyStartingShield(Flat: effect.EnemyShield.FlatIn(clampedAct), Percent: effect.EnemyShield.MaxHpFraction),
            PlayerOffenseMultiplier: effect.PlayerOffenseMultiplier,
            PulseStartManaBonus: effect.PulseManaBonus,
            OpeningFrontlineStasis: effect.OpeningStasis);
    }
}
