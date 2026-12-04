namespace AstralBreach.Domain.Content;

/// <summary>How a sector modifier changes the battle fought in it.</summary>
/// <param name="HpMultiplier">What the enemies' Max HP is multiplied by.</param>
/// <param name="DamageMultiplier">What the enemies' attack and Flux damage is multiplied by.</param>
/// <param name="EnemyShield">The shield the enemies open the battle with.</param>
/// <param name="PlayerOffenseMultiplier">What the player's attack and Flux damage is multiplied by.</param>
/// <param name="PulseManaBonus">The mana every unit gains as each Clash Pulse starts.</param>
/// <param name="OpeningStasis">The Stasis the player's frontline starts the first Clash Pulse with.</param>
public sealed record SectorCombatEffect(
    double HpMultiplier,
    double DamageMultiplier,
    EnemyShieldRule EnemyShield,
    double PlayerOffenseMultiplier,
    int PulseManaBonus,
    int OpeningStasis)
{
    /// <summary>A sector that changes nothing about the battle.</summary>
    public static SectorCombatEffect Unchanged { get; } = new(1.0, 1.0, EnemyShieldRule.None, 1.0, 0, 0);
}
