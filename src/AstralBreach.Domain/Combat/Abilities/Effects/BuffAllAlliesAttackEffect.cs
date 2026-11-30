using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffAllAlliesAttackEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_attack";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusAttack: amount);
        }
    }
}
