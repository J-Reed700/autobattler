using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffAllAlliesHasteEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_haste";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount <= 0)
        {
            return;
        }

        double bonusHaste = spec.Amount / 100.0;
        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusHaste: bonusHaste);
        }
    }
}
