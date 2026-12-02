namespace AstralBreach.Domain.Content;

/// <summary>How much tougher and sooner a breach depth's enemies come.</summary>
/// <param name="HpMultiplier">What every enemy's HP is multiplied by.</param>
/// <param name="DamageMultiplier">What every enemy's Attack and Flux are multiplied by.</param>
/// <param name="EliteBossHpBonusMultiplier">What an elite's or a boss's HP is further multiplied by.</param>
/// <param name="EliteBossCooldownMultiplier">What an elite's or a boss's attack cooldown is multiplied by.</param>
/// <param name="WavePulseReduction">How many pulses sooner reinforcement waves arrive.</param>
public sealed record BreachEnemyModifiers(
    double HpMultiplier,
    double DamageMultiplier,
    double EliteBossHpBonusMultiplier,
    double EliteBossCooldownMultiplier,
    int WavePulseReduction)
{
    /// <summary>What the HP of an enemy in a fight is further multiplied by: the elite and boss bonus in an elite or boss fight, else nothing.</summary>
    public double EliteBossHpBonusFor(bool isEliteOrBoss) => isEliteOrBoss ? EliteBossHpBonusMultiplier : 1.0;

    /// <summary>What the attack cooldown of an enemy in a fight is multiplied by: the elite and boss change in an elite or boss fight, else nothing.</summary>
    public double EliteBossCooldownFor(bool isEliteOrBoss) => isEliteOrBoss ? EliteBossCooldownMultiplier : 1.0;
}
