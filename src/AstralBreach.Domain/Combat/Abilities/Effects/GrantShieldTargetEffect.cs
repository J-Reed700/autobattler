using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount);
    }
}
