using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class PullEnemyAndExposeEffect : IAbilityEffectHandler
{
    public string EffectKey => "pull_enemy_and_expose";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord anchor = ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(1, 2);

        ctx.Battle.PullUnitToward(target.Id, anchor, Math.Max(1, spec.Range));

        int damage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (target.IsAlive && damage > 0)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, damage, DamageType.Kinetic, ctx.IsAbilityEffect);
        }

        if (target.IsAlive && spec.Status.HasValue && spec.StatusStacks > 0)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, target.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}
