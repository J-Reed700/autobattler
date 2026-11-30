using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DetonateBlightTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_blight_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int stacks = ctx.PrimaryTarget.Statuses.GetStacks(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        HexCoord? center = ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) ?? ctx.TargetHex;
        int perStack = Math.Max(1, spec.Amount);
        int damage = stacks * perStack;
        ctx.PrimaryTarget.Statuses.ConsumeStacks(StatusType.Blight, stacks);

        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, damage, spec.DamageType, ctx.IsAbilityEffect);

        if (spec.Radius >= 1 && center.HasValue)
        {
            int splash = Math.Max(1, damage / 2);
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            var adjacent = ctx.Battle.GetAliveUnits(enemyFaction)
                .Where(u => u.Id != ctx.PrimaryTarget.Id)
                .Where(u =>
                {
                    HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                    return pos.HasValue && center.Value.DistanceTo(pos.Value) <= spec.Radius;
                })
                .OrderBy(u => u.Id)
                .ToList();

            foreach (Unit victim in adjacent)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, splash, spec.DamageType, ctx.IsAbilityEffect);
            }
        }
    }
}
