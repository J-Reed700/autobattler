using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldSelfClusterEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_self_cluster";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && center.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}
