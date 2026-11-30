using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class FillManaTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "fill_mana_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        if (target.Stats.MaxMana > 0 && target.Mana < target.Stats.MaxMana)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, target.Id, target.Stats.MaxMana - target.Mana);
        }

        if (spec.Amount > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusFlux: spec.Amount);
        }
    }
}
