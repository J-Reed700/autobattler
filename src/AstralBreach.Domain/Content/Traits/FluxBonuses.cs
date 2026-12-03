namespace AstralBreach.Domain.Content.Traits;

/// <summary>Flux: allied mana regeneration and Flux ability damage are multiplied.</summary>
public sealed class FluxBonuses(TieredBonus<double> manaRegen, TieredBonus<double> fluxPower)
{
    public TieredBonus<double> ManaRegen { get; } = manaRegen;

    public TieredBonus<double> FluxPower { get; } = fluxPower;
}
