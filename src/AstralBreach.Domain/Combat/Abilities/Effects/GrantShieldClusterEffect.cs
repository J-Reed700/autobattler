using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldClusterEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_cluster";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex
            ?? (ctx.PrimaryTarget is not null ? ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) : null);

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
