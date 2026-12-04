using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// What raises a hit before it lands: the source's own side's Flux and Forge synergies on ability Flux damage, and
/// critical hits with its Reaper synergy.
/// </summary>
internal sealed class DamageBonuses(BattleSynergies synergies, IRandomNumberGenerator rng)
{
    /// <summary>
    /// <paramref name="amount"/> raised by the source's side's Flux synergy, and its Forge synergy for a unit of the
    /// Forge offense's tier, when it is ability Flux damage from a unit; otherwise as it is.
    /// </summary>
    public int WithFlux(Unit? source, int amount, DamageType damageType, DamageOrigin origin)
    {
        if (!origin.IsAbility() || damageType != DamageType.Flux || source is null)
        {
            return amount;
        }

        TraitSynergies side = synergies.For(source.Faction);
        double multiplier = side.FluxMultiplier * side.ForgeOffenseFor(source);
        return multiplier > 1.0 ? (int)Math.Round(amount * multiplier) : amount;
    }

    /// <summary>
    /// Rolls whether a hit that may crit, as its origin decides, does, at the source's chance raised by its side's Reaper synergy, and returns
    /// the critical amount; null when it does not crit. A roll is drawn only when the chance is above 0.
    /// </summary>
    public int? Critical(Unit? source, int amount, DamageOrigin origin)
    {
        if (!origin.CanCrit() || source is null)
        {
            return null;
        }

        TraitSynergies side = synergies.For(source.Faction);
        double chance = Math.Clamp(source.Stats.Offense.CritChance + side.BonusCritChance, 0.0, 1.0);
        double multiplier = source.Stats.Offense.CritMultiplier + side.BonusCritMultiplier;
        return chance > 0.0 && rng.NextDouble() < chance ? (int)Math.Round(amount * multiplier) : null;
    }
}
