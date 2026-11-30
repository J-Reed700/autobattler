using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Forge: an armament shields the allied unit it attaches to and a forged construct is shielded too, each pulse grants
/// Stars, and the second tier multiplies the attack and Flux damage of higher-tier units.
/// </summary>
internal sealed class ForgeBonuses(TieredBonus<int> armamentShield, TieredBonus<int> pulseStars, TieredBonus<double> highTierOffense)
{
    public TieredBonus<int> ArmamentShield { get; } = armamentShield;

    public TieredBonus<int> PulseStars { get; } = pulseStars;

    public TieredBonus<double> HighTierOffense { get; } = highTierOffense;

    // "Tier 2+" restates the unit tier that CombatTickService and BattleAggregate check before applying
    // HighTierOffense (Tier >= 2); that threshold is not in this table, so it stays written out.
    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Amount(armamentShield.Tier1)} Forge Shield/+{Amount(pulseStars.Tier1)} Star",
            $"+{Amount(pulseStars.Tier2)} Stars & +{PercentOver(highTierOffense.Tier2)}% Tier 2+ ATK/Flux"),
        Tier1: $"+{Amount(armamentShield.Tier1)} Shield on Armament/Forge & +{Amount(pulseStars.Tier1)} Star/Pulse",
        Tier2: $"+{Amount(armamentShield.Tier2)} Forge Shield, +{Amount(pulseStars.Tier2)} Stars/Pulse & " +
               $"+{PercentOver(highTierOffense.Tier2)}% Tier 2+ ATK/Flux");
}
