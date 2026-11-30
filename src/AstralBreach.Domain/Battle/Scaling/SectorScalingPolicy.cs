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
        BreachDepthModifiers depthMods = BreachDepthModifiers.ForDepth(breachDepth);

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

        double modHp = 1.0;
        double modDmg = 1.0;
        int enemyShieldFlat = 0;
        double enemyShieldPct = 0.0;
        double playerOffenseMult = 1.0;
        int pulseManaBonus = 0;
        int openingStasis = 0;

        switch (modifier)
        {
            case SectorModifier.Overclocked:
                modHp = 1.20;
                modDmg = 1.15;
                enemyShieldFlat = 15 + ((clampedAct - 1) * 5);
                break;

            case SectorModifier.IonStorm:
                pulseManaBonus = 20;
                break;

            case SectorModifier.ReinforcedPerimeter:
                enemyShieldPct = 0.18;
                break;

            case SectorModifier.FluxSurge:
                modDmg = 1.15;
                playerOffenseMult = 1.15;
                break;

            case SectorModifier.BountySignal:
                modHp = 1.12;
                break;

            case SectorModifier.GravityWell:
                openingStasis = 2;
                break;
        }

        double totalHp = actHp * floorHp * modHp * depthMods.EnemyHpMultiplier *
                         (isEliteOrBoss ? depthMods.EliteBossHpBonusMultiplier : 1.0);
        double totalDmg = actDmg * floorDmg * modDmg * depthMods.EnemyDamageMultiplier;

        return new SectorCombatScaling(
            EnemyHpMultiplier: Math.Round(totalHp, 4),
            EnemyDamageMultiplier: Math.Round(totalDmg, 4),
            EnemyBonusArmor: actArmor,
            EnemyBonusHaste: actHaste,
            EliteBossCooldownMultiplier: isEliteOrBoss ? depthMods.EliteBossCooldownMultiplier : 1.0,
            EnemyStartingShieldFlat: enemyShieldFlat,
            EnemyStartingShieldPercent: enemyShieldPct,
            PlayerOffenseMultiplier: playerOffenseMult,
            PulseStartManaBonus: pulseManaBonus,
            OpeningFrontlineStasis: openingStasis);
    }
}
