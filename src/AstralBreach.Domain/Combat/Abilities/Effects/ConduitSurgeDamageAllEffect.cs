using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ConduitSurgeDamageAllEffect : IAbilityEffectHandler
{
    public string EffectKey => "conduit_surge_damage_all";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int perConduit = Math.Max(1, spec.Radius);
        int damage = Math.Max(0, AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (ctx.Battle.Conduit * perConduit));

        foreach (Unit enemy in ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id))
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, damage);
        }

        ctx.Battle.ShiftPolarity();
    }
}
