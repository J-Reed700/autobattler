using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class KnockbackAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "knockback_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int collisionDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int baseDamage = Math.Max(6, collisionDamage / 2);
        int pushDistance = Math.Max(1, spec.Range > 0 ? spec.Range : 1);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;

        List<Unit> victims = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, radius);
        foreach (Unit victim in victims)
        {
            if (!victim.IsAlive)
            {
                continue;
            }

            ctx.Battle.KnockbackUnit(
                ctx.SourceUnit?.Id,
                victim.Id,
                center.Value,
                pushDistance,
                collisionDamage,
                spec.Status,
                spec.StatusStacks);

            if (victim.IsAlive)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, baseDamage, DamageType.Kinetic, ctx.IsAbilityEffect);
            }
        }
    }
}
