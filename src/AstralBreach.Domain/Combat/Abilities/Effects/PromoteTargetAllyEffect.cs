using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class PromoteTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "promote_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive || target.Faction != ctx.SourceFaction || target.IsCommander)
        {
            return;
        }

        ctx.Battle.PromoteUnit(target.Id);
        if (spec.Amount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, spec.Amount);
        }
    }
}
