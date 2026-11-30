using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
        if (spec.Status.HasValue && spec.StatusStacks > 0 && ctx.PrimaryTarget.IsAlive)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}
