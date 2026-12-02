namespace AstralBreach.Domain.Battle.Scaling;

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
