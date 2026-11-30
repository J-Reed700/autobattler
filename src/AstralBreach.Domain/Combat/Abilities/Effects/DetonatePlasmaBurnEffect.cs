using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DetonatePlasmaBurnEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_plasma_burn";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? target = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive
            ? ctx.PrimaryTarget
            : ctx.Battle.GetAliveUnits(enemyFaction)
                .Where(u => u.Statuses.GetStacks(StatusType.PlasmaBurn) > 0)
                .OrderByDescending(u => u.Statuses.GetStacks(StatusType.PlasmaBurn))
                .ThenBy(u => u.Id)
                .FirstOrDefault();

        if (target is null || !target.IsAlive)
        {
            return;
        }

        int stacks = target.Statuses.ConsumeAll(StatusType.PlasmaBurn);
        if (stacks <= 0)
        {
            return;
        }

        HexCoord? center = ctx.Battle.Grid.GetUnitPosition(target.Id) ?? ctx.TargetHex;
        int perStack = Math.Max(1, spec.Amount + (ctx.Battle.Conduit / 2));
        int damage = stacks * perStack;
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, damage, DamageType.Flux, ctx.IsAbilityEffect);

        if (spec.Radius >= 1 && center.HasValue)
        {
            int splash = Math.Max(1, damage / 2);
            var nearby = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, spec.Radius)
                .Where(u => u.Id != target.Id)
                .ToList();

            foreach (Unit victim in nearby)
            {
                if (!victim.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, splash, DamageType.Flux, ctx.IsAbilityEffect);
            }
        }
    }
}
