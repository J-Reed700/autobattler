using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Reaper: allied crit chance and crit multiplier are raised.</summary>
internal sealed class ReaperBonuses(TieredBonus<double> critChance, TieredBonus<double> critMultiplier)
{
    public TieredBonus<double> CritChance { get; } = critChance;

    public TieredBonus<double> CritMultiplier { get; } = critMultiplier;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Percent(critChance.Tier1)}% Crit/+{Percent(critMultiplier.Tier1)}% DMG",
            $"+{Percent(critChance.Tier2)}%/+{Percent(critMultiplier.Tier2)}%"),
        Tier1: $"+{Percent(critChance.Tier1)}% Crit Chance & +{Percent(critMultiplier.Tier1)}% Crit Damage",
        Tier2: $"+{Percent(critChance.Tier2)}% Crit Chance & +{Percent(critMultiplier.Tier2)}% Crit Damage");
}
