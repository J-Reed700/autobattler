using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ApplyStatusTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive || !spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Status.Value, spec.StatusStacks);
    }
}
