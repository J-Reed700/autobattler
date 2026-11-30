using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class CleanseTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "cleanse_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        ctx.Battle.CleanseUnitStatuses(ctx.PrimaryTarget.Id);
    }
}
