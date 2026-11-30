using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Aegis: allied shielding is multiplied, and the second tier shields the team as each pulse starts.</summary>
internal sealed class AegisBonuses(TieredBonus<double> shielding, TieredBonus<int> pulseTeamShield)
{
    public TieredBonus<double> Shielding { get; } = shielding;

    public TieredBonus<int> PulseTeamShield { get; } = pulseTeamShield;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{PercentOver(shielding.Tier1)}% Shield",
            $"+{PercentOver(shielding.Tier2)}% & +{Amount(pulseTeamShield.Tier2)} Pulse Shield"),
        Tier1: $"+{PercentOver(shielding.Tier1)}% Allied Shielding",
        Tier2: $"+{PercentOver(shielding.Tier2)}% Shielding & +{Amount(pulseTeamShield.Tier2)} Team Shield/Pulse");
}
