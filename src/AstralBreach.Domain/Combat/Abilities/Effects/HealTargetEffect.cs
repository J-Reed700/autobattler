using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class HealTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount);
    }
}
