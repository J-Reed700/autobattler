using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DashAndCleaveEffect : IAbilityEffectHandler
{
    public string EffectKey => "dash_and_cleave";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? dasher = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (dasher is null)
        {
            return;
        }

        HexCoord? startPos = ctx.Battle.Grid.GetUnitPosition(dasher.Id);
        if (!startPos.HasValue)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? nearestEnemy = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(e =>
            {
                HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                return p.HasValue ? startPos.Value.DistanceTo(p.Value) : int.MaxValue;
            })
            .ThenBy(e => e.Id)
            .FirstOrDefault();

        if (nearestEnemy is not null && ctx.Battle.Grid.GetUnitPosition(nearestEnemy.Id) is HexCoord enemyPos)
        {
            ctx.Battle.DashUnitToward(dasher.Id, enemyPos, Math.Max(1, spec.Range));
        }

        HexCoord? newPos = ctx.Battle.Grid.GetUnitPosition(dasher.Id);
        if (!newPos.HasValue)
        {
            return;
        }

        int damage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        List<Unit> adjacentEnemies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, newPos.Value, radius: 1);
        foreach (Unit enemy in adjacentEnemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            if (damage > 0)
            {
                ctx.Battle.DealDamage(dasher.Id, enemy.Id, damage, DamageType.Kinetic, ctx.IsAbilityEffect);
            }

            if (enemy.IsAlive && spec.Status.HasValue && spec.StatusStacks > 0)
            {
                ctx.Battle.ApplyStatus(dasher.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }

        Unit? knockTarget = adjacentEnemies.FirstOrDefault(e => e.IsAlive);
        if (knockTarget is not null)
        {
            ctx.Battle.KnockbackUnit(
                dasher.Id,
                knockTarget.Id,
                newPos.Value,
                distance: 1,
                collisionDamage: damage,
                collisionStatus: spec.Status,
                collisionStatusStacks: spec.StatusStacks);
        }
    }
}
