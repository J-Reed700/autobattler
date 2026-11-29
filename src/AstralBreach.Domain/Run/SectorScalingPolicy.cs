using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record SectorModifierInfo(
    SectorModifier Modifier,
    string Title,
    string ShortTag,
    string CombatRule,
    string RewardBonus);

public sealed record SectorCombatScaling(
    double EnemyHpMultiplier,
    double EnemyDamageMultiplier,
    int EnemyBonusArmor,
    double EnemyBonusHaste,
    double EliteBossCooldownMultiplier,
    int EnemyStartingShieldFlat,
    double EnemyStartingShieldPercent,
    double PlayerOffenseMultiplier,
    int PulseStartManaBonus,
    int OpeningFrontlineStasis);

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

    public static SectorModifierInfo GetModifierInfo(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => new SectorModifierInfo(
            SectorModifier.Overclocked,
            "APEX OVERCLOCKED",
            "APEX",
            "Hostiles gain +20% HP, +15% Attack, and start with bonus Shield.",
            "+50% Salvage, guaranteed Heroic card draft & boosted Mythic gear/Relic spoils."),

        SectorModifier.IonStorm => new SectorModifierInfo(
            SectorModifier.IonStorm,
            "ION STORM",
            "ION",
            "All units gain +20 Mana at the start of every Clash Pulse.",
            "+15% Bonus Salvage on victory."),

        SectorModifier.ReinforcedPerimeter => new SectorModifierInfo(
            SectorModifier.ReinforcedPerimeter,
            "FORTIFIED SECTOR",
            "SHIELD",
            "Hostiles open battle with +18% Max HP as Shield.",
            "+25% Bonus Salvage on victory."),

        SectorModifier.FluxSurge => new SectorModifierInfo(
            SectorModifier.FluxSurge,
            "FLUX SURGE",
            "SURGE",
            "High-lethality sector: all units deal +15% Attack & Flux damage.",
            "All drafted reward cards drop pre-upgraded (+1)."),

        SectorModifier.BountySignal => new SectorModifierInfo(
            SectorModifier.BountySignal,
            "HIGH-VALUE BOUNTY",
            "BOUNTY",
            "Hostiles reinforced with +12% Max HP.",
            "+45 Bonus Salvage & guaranteed Cybernetic Gear drop."),

        SectorModifier.GravityWell => new SectorModifierInfo(
            SectorModifier.GravityWell,
            "GRAVITY WELL",
            "GRAV",
            "Frontline units start Pulse 1 afflicted with 2 Stasis.",
            "+20% Bonus Salvage on victory."),

        _ => new SectorModifierInfo(
            SectorModifier.None,
            "STANDARD SECTOR",
            string.Empty,
            "No environmental anomalies detected.",
            "Standard sector salvage and draft rewards.")
    };
}
