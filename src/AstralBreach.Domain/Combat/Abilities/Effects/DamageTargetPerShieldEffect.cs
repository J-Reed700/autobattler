using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageTargetPerShieldEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target_per_shield";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        Unit? victim;
        int shieldSource;
        if (ctx.PrimaryTarget.Faction == ctx.SourceFaction)
        {
            shieldSource = ctx.PrimaryTarget.Shield;
            HexCoord? anchorPos = ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) ?? ctx.TargetHex;
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            victim = ctx.Battle.GetAliveUnits(enemyFaction)
                .OrderBy(e =>
                {
                    HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                    return anchorPos.HasValue && p.HasValue ? anchorPos.Value.DistanceTo(p.Value) : int.MaxValue;
                })
                .ThenBy(e => e.Id)
                .FirstOrDefault();
        }
        else
        {
            shieldSource = ctx.SourceUnit?.Shield ?? 0;
            victim = ctx.PrimaryTarget;
        }

        if (victim is null || !victim.IsAlive)
        {
            return;
        }

        double shieldRatio = spec.FluxScaling > 0.0 ? spec.FluxScaling : 0.75;
        int baseDamage = spec.Amount + (int)Math.Round(shieldSource * shieldRatio);
        if (ctx.SourceUnit is not null && ctx.SourceUnit.Tier >= 3)
        {
            baseDamage = (int)Math.Round(baseDamage * ctx.SourceUnit.ApexAbilityMultiplier);
        }

        AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, victim, Math.Max(0, baseDamage));
    }
}
