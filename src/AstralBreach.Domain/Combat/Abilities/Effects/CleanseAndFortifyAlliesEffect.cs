using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class CleanseAndFortifyAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "cleanse_and_fortify_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        List<Unit> allies;
        if (spec.Radius > 0)
        {
            HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
            if (!center.HasValue)
            {
                return;
            }

            allies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, spec.Radius);
        }
        else
        {
            allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        }

        int healAmount = spec.Amount > 0 ? AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) : 0;
        foreach (Unit ally in allies)
        {
            ctx.Battle.CleanseUnitStatuses(ally.Id);
            if (healAmount > 0)
            {
                ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ally.Id, healAmount);
            }

            if (spec.Range > 0)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, spec.Range);
            }
        }
    }
}
