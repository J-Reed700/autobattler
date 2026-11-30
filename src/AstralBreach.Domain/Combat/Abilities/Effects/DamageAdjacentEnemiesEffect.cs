using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;

        var victims = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && origin.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit victim in victims)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
            if (spec.Status.HasValue && spec.StatusStacks > 0 && victim.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}
