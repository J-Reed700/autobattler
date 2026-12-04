using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// The raw Kinetic damage a unit's basic attack strikes for: its effective attack, plus any Swarm attack bonus,
/// multiplied by any Forge offense bonus its side grants it.
/// </summary>
public static class BasicAttackDamage
{
    public static int For(Unit attacker, TraitSynergies synergies)
    {
        ArgumentNullException.ThrowIfNull(attacker);
        ArgumentNullException.ThrowIfNull(synergies);

        int attackDamage = attacker.EffectiveAttack;
        if (attacker.Definition.Profile.HasTrait(UnitTrait.Swarm))
        {
            attackDamage += synergies.SwarmAttackBonus;
        }

        double forgeMult = synergies.ForgeOffenseFor(attacker);
        return forgeMult > 1.0 ? (int)Math.Round(attackDamage * forgeMult) : attackDamage;
    }
}
