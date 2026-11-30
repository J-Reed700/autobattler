using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class AttachAugmentEffect : IAbilityEffectHandler
{
    public string EffectKey => "attach_augment";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.AugmentDefId.HasValue || ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        ctx.Battle.AttachAugment(ctx.PrimaryTarget.Id, spec.AugmentDefId.Value);
    }
}
