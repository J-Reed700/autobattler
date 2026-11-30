using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Flux: allied mana regeneration and Flux ability damage are multiplied.</summary>
internal sealed class FluxBonuses(TieredBonus<double> manaRegen, TieredBonus<double> fluxPower)
{
    public TieredBonus<double> ManaRegen { get; } = manaRegen;

    public TieredBonus<double> FluxPower { get; } = fluxPower;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{PercentOver(manaRegen.Tier1)}% Mana/+{PercentOver(fluxPower.Tier1)}% Flux",
            $"+{PercentOver(manaRegen.Tier2)}%/+{PercentOver(fluxPower.Tier2)}%"),
        Tier1: $"+{PercentOver(manaRegen.Tier1)}% Mana Regen & +{PercentOver(fluxPower.Tier1)}% Flux Power",
        Tier2: $"+{PercentOver(manaRegen.Tier2)}% Mana Regen & +{PercentOver(fluxPower.Tier2)}% Flux Power");
}
