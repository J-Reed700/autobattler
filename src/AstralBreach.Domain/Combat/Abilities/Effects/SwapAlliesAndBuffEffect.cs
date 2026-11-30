using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class SwapAlliesAndBuffEffect : IAbilityEffectHandler
{
    public string EffectKey => "swap_allies_and_buff";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        Unit? partner = null;
        if (commander is not null && commander.IsAlive && commander.Id != target.Id)
        {
            partner = commander;
        }
        else
        {
            HexCoord? targetPos = ctx.Battle.Grid.GetUnitPosition(target.Id);
            partner = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
                .Where(u => u.Id != target.Id)
                .OrderByDescending(u =>
                {
                    HexCoord? p = ctx.Battle.Grid.GetUnitPosition(u.Id);
                    return targetPos.HasValue && p.HasValue ? targetPos.Value.DistanceTo(p.Value) : -1;
                })
                .ThenBy(u => u.Id)
                .FirstOrDefault();
        }

        if (partner is null)
        {
            return;
        }

        ctx.Battle.SwapUnits(target.Id, partner.Id);

        int shieldAmount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (shieldAmount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, shieldAmount);
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, partner.Id, shieldAmount);
        }

        if (spec.Range > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusAttack: spec.Range);
            ctx.Battle.BuffUnitStats(partner.Id, bonusAttack: spec.Range);
        }
    }
}
