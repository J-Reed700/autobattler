using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class HasteAndManaAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "haste_and_mana_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        double hasteBonus = Math.Max(0.0, spec.FluxScaling);
        int manaBonus = Math.Max(0, spec.Amount);
        int shieldBonus = Math.Max(0, spec.StatusStacks);

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            if (!ally.IsAlive)
            {
                continue;
            }

            if (hasteBonus > 0.0)
            {
                ctx.Battle.BuffUnitStats(ally.Id, bonusHaste: hasteBonus);
            }

            if (manaBonus > 0)
            {
                ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, manaBonus);
            }

            if (shieldBonus > 0)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, shieldBonus);
            }
        }
    }
}
