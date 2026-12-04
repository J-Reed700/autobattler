namespace AstralBreach.Domain.Content.Traits;

/// <summary>Aegis: allied shielding is multiplied, and the second tier shields the team as each pulse starts.</summary>
public sealed class AegisBonuses(TieredBonus<double> shielding, TieredBonus<int> pulseTeamShield)
{
    public TieredBonus<double> Shielding { get; } = shielding;

    public TieredBonus<int> PulseTeamShield { get; } = pulseTeamShield;
}
