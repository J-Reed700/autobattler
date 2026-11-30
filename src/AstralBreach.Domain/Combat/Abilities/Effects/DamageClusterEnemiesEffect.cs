using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageClusterEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_cluster_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        List<Unit> victims = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, radius);

        foreach (Unit victim in victims)
        {
            if (!victim.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, victim, amount);
        }
    }
}
