namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Every trait synergy bonus at each tier, stated once: <see cref="TraitSynergyService"/> reads its rules and its
/// bonus text from these values.
/// </summary>
internal static class TraitBonusTable
{
    public static AegisBonuses Aegis { get; } = new(
        shielding: new(Inactive: 1.0, Tier1: 1.25, Tier2: 1.60),
        pulseTeamShield: TieredBonus<int>.FromTier2(inactive: 0, value: 12));

    public static FluxBonuses Flux { get; } = new(
        manaRegen: new(Inactive: 1.0, Tier1: 1.30, Tier2: 1.65),
        fluxPower: new(Inactive: 1.0, Tier1: 1.15, Tier2: 1.35));

    public static SwarmBonuses Swarm { get; } = new(
        attack: new(Inactive: 0, Tier1: 4, Tier2: 10),
        deathDronesPerPulse: new(Inactive: 0, Tier1: 2, Tier2: 4));

    public static BlightBonuses Blight { get; } = new(
        damagePerStack: new(Inactive: 0, Tier1: 3, Tier2: 5));

    public static ChronoBonuses Chrono { get; } = new(
        haste: new(Inactive: 1.0, Tier1: 1.15, Tier2: 1.30),
        pulseEnemyStasis: TieredBonus<int>.FromTier2(inactive: 0, value: 2));

    public static ReaperBonuses Reaper { get; } = new(
        critChance: new(Inactive: 0.0, Tier1: 0.20, Tier2: 0.40),
        critMultiplier: new(Inactive: 0.0, Tier1: 0.25, Tier2: 0.50));

    public static ForgeBonuses Forge { get; } = new(
        armamentShield: TieredBonus<int>.FromTier1(inactive: 0, value: 8),
        pulseStars: new(Inactive: 0, Tier1: 1, Tier2: 2),
        highTierOffense: TieredBonus<double>.FromTier2(inactive: 1.0, value: 1.15));

    public static EclipseBonuses Eclipse { get; } = new(
        shiftConduit: new(Inactive: 0, Tier1: 4, Tier2: 8),
        solarBurn: TieredBonus<int>.FromTier2(inactive: 0, value: 2),
        umbralShield: TieredBonus<int>.FromTier2(inactive: 0, value: 12));

    public static KineticBonuses Kinetic { get; } = new(
        shiftShield: new(Inactive: 0, Tier1: 6, Tier2: 12),
        shiftAttack: new(Inactive: 0, Tier1: 1, Tier2: 2),
        collisionDamage: TieredBonus<double>.FromTier2(inactive: 1.0, value: 1.50));
}
