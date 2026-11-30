using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageAllEnemiesPerStarEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_per_star";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int stars = ctx.Battle.Stars;
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (spec.Range * stars);
        if (spec.Radius > 0 && stars > 0)
        {
            ctx.Battle.TrySpendStars(stars);
        }

        if (amount <= 0)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount);
        }
    }
}
