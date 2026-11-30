using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class HealAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit ally in allies)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}
