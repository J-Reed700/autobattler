namespace AstralBreach.Domain.Battle.Scaling;

/// <summary>How a sector changes the stats of the enemies that enter it, as the run goes deeper.</summary>
/// <param name="HpMultiplier">What each enemy's Max HP is multiplied by.</param>
/// <param name="DamageMultiplier">What each enemy's Attack and Flux are multiplied by.</param>
/// <param name="BonusArmor">The Armor added to each enemy's.</param>
/// <param name="BonusHaste">The Haste added to each enemy's.</param>
/// <param name="EliteBossCooldownMultiplier">What an elite's or a boss's attack cooldown is multiplied by.</param>
public sealed record EnemyStatScaling(
    double HpMultiplier,
    double DamageMultiplier,
    int BonusArmor,
    double BonusHaste,
    double EliteBossCooldownMultiplier)
{
    /// <summary>Below this a scaling factor is taken to be exactly 1.</summary>
    private const double Tolerance = 0.0001;

    /// <summary>Whether the scaling changes an enemy's stats at all; one that does not leaves its stats as they are.</summary>
    public bool ChangesStats =>
        Math.Abs(HpMultiplier - 1.0) > Tolerance ||
        Math.Abs(DamageMultiplier - 1.0) > Tolerance ||
        BonusArmor > 0 ||
        BonusHaste > 0.0 ||
        EliteBossCooldownMultiplier < 1.0;
}
