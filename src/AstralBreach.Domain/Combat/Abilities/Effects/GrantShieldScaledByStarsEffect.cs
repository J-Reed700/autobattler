using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldScaledByStarsEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_scaled_by_stars";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (spec.Range * ctx.Battle.Stars);
        if (amount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, amount);
        }
    }
}
