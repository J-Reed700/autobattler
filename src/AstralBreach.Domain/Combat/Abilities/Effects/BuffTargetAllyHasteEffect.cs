using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffTargetAllyHasteEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_ally_haste";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null || spec.Amount <= 0)
        {
            return;
        }

        ctx.Battle.BuffUnitStats(target.Id, bonusHaste: spec.Amount / 100.0);
    }
}
