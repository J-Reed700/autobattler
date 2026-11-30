using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantManaAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_mana_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u => u.Stats.MaxMana > 0)
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, spec.Amount);
        }
    }
}
