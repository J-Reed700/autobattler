using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class PromoteAndShieldAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "promote_and_shield_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        if (!target.IsCommander)
        {
            ctx.Battle.PromoteUnit(target.Id);
        }

        int shieldAmount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (shieldAmount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, shieldAmount);
        }

        if (spec.Range > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusHaste: spec.Range * 0.01);
        }
    }
}
