using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldAllAlliesXEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_all_allies_x";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int x = Math.Max(0, ctx.XValue);
        if (x <= 0)
        {
            return;
        }

        int amount = (spec.Amount * x) + (int)Math.Round((ctx.SourceUnit?.EffectiveFlux ?? 0) * spec.FluxScaling);
        if (amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}
