namespace AstralBreach.Domain.Battle.Scaling;

/// <summary>How the sector a battle is fought in changes it: the enemy's stats and shields, and what it gives the player.</summary>
/// <param name="EnemyStats">How the sector changes the stats of the enemies that enter it.</param>
/// <param name="EnemyStartingShield">The Shield the sector gives each enemy as it enters.</param>
/// <param name="PlayerOffenseMultiplier">What the player's units' Attack and Flux are multiplied by; 1 or less changes nothing.</param>
/// <param name="PulseStartManaBonus">The mana each living unit with mana on either side gains as each pulse starts.</param>
/// <param name="OpeningFrontlineStasis">The Stasis non-Commander frontline units on either side start the first pulse with.</param>
public sealed record SectorCombatScaling(
    EnemyStatScaling EnemyStats,
    EnemyStartingShield EnemyStartingShield,
    double PlayerOffenseMultiplier,
    int PulseStartManaBonus,
    int OpeningFrontlineStasis);
