using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffClusterArmorEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_cluster_armor";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (!center.HasValue || amount <= 0)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        List<Unit> allies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, radius);
        foreach (Unit ally in allies)
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusArmor: amount);
        }
    }
}
