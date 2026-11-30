using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class KnockbackTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "knockback_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        int collisionDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int baseDamage = Math.Max(6, collisionDamage / 2);
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord awayFrom = ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(0, 2);

        ctx.Battle.KnockbackUnit(
            ctx.SourceUnit?.Id,
            target.Id,
            awayFrom,
            Math.Max(1, spec.Range),
            collisionDamage,
            spec.Status,
            spec.StatusStacks);

        if (target.IsAlive)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, baseDamage, DamageType.Kinetic, ctx.IsAbilityEffect);
        }
    }
}
