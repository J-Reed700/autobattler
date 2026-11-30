using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageTargetKillRefundEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target_kill_refund";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, target, amount))
        {
            AbilityEffectRegistry.ApplyKillRefund(spec, ctx, minEnergyRefund: 1);
        }
    }
}
