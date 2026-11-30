using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffTargetAllyStatsEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_ally_stats";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Range);
        int bonusArmor = Math.Max(0, spec.Radius);
        if (bonusAttack == 0 && bonusFlux == 0 && bonusArmor == 0)
        {
            return;
        }

        ctx.Battle.BuffUnitStats(target.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux, bonusArmor: bonusArmor);
    }
}
