using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageLowestHpEnemyEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_lowest_hp_enemy";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? target = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(u => u.CurrentHp + u.Shield)
            .ThenBy(u => u.Id)
            .FirstOrDefault();

        if (target is null)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
        if (spec.Status.HasValue && spec.StatusStacks > 0 && target.IsAlive)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, target.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}
