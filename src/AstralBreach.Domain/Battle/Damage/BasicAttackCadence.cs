using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// A unit's effective attack speed and the ticks between its basic attacks, combining its own status-adjusted haste
/// with its faction's trait synergy multiplier.
/// </summary>
public static class BasicAttackCadence
{
    /// <summary>Attacks per second after Stasis slow and faction Haste synergies.</summary>
    public static double EffectiveHaste(Unit unit, TraitSynergies synergies)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(synergies);
        return unit.EffectiveHaste * synergies.HasteMultiplier;
    }

    /// <summary>
    /// Simulation ticks between basic attacks for <paramref name="unit"/> under <paramref name="synergies"/>, floored
    /// at <see cref="UnitOffense.MinimumHaste"/> so extreme slow never divides by zero.
    /// </summary>
    public static double TicksPerAttack(Unit unit, TraitSynergies synergies) =>
        BattleTempo.TicksPerSecond / Math.Max(UnitOffense.MinimumHaste, EffectiveHaste(unit, synergies));
}
