using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>What raises a hit before it lands: the player's Flux synergies on ability Flux damage, and critical hits.</summary>
internal sealed class DamageBonuses(PlayerSynergies synergies, IRandomNumberGenerator rng)
{
    /// <summary>
    /// <paramref name="amount"/> raised by the Flux synergy, and by the Forge synergy for a promoted unit, when it is
    /// ability Flux damage from a player unit; otherwise as it is.
    /// </summary>
    public int WithFlux(Unit? source, int amount, DamageType damageType, bool isAbilityDamage)
    {
        if (!isAbilityDamage || damageType != DamageType.Flux || source is null || source.Faction != Faction.Player)
        {
            return amount;
        }

        double multiplier = TraitSynergyService.GetFluxMultiplier(synergies.Active);
        if (source.Tier >= 2)
        {
            multiplier *= TraitSynergyService.GetForgeTier2OffenseMultiplier(synergies.Active);
        }

        return multiplier > 1.0 ? (int)Math.Round(amount * multiplier) : amount;
    }

    /// <summary>
    /// Rolls whether a hit that may crit does, at the source's chance and with the player's synergies for a player
    /// unit, and returns the critical amount; null when it does not crit. A roll is drawn only when the chance is
    /// above 0.
    /// </summary>
    public int? Critical(Unit? source, int amount, bool allowCrit)
    {
        if (!allowCrit || source is null)
        {
            return null;
        }

        double chance = source.Stats.CritChance;
        double multiplier = Math.Max(1.0, source.Stats.CritMultiplier);
        if (source.Faction == Faction.Player)
        {
            chance = Math.Clamp(chance + TraitSynergyService.GetBonusCritChance(synergies.Active), 0.0, 1.0);
            multiplier += TraitSynergyService.GetBonusCritMultiplier(synergies.Active);
        }

        return chance > 0.0 && rng.NextDouble() < chance ? (int)Math.Round(amount * multiplier) : null;
    }
}
