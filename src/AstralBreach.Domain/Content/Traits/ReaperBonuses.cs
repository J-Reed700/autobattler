namespace AstralBreach.Domain.Content.Traits;

/// <summary>Reaper: allied crit chance and crit multiplier are raised.</summary>
public sealed class ReaperBonuses(TieredBonus<double> critChance, TieredBonus<double> critMultiplier)
{
    public TieredBonus<double> CritChance { get; } = critChance;

    public TieredBonus<double> CritMultiplier { get; } = critMultiplier;
}
