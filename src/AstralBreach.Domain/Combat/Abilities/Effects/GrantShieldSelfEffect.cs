using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldSelfEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_self";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceUnit is null || !ctx.SourceUnit.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.GrantShield(ctx.SourceUnit.Id, ctx.SourceUnit.Id, amount);
    }
}
