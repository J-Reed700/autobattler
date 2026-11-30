using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageHexLineEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_hex_line";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.SourceUnit is not null
            ? ctx.Battle.Grid.GetUnitPosition(ctx.SourceUnit.Id)
            : null;
        HexCoord? targetHex = ctx.TargetHex
            ?? (ctx.PrimaryTarget is not null ? ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) : null);

        if (!origin.HasValue || !targetHex.HasValue || origin.Value == targetHex.Value)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        IReadOnlyList<HexCoord> line = origin.Value.GetLineTo(targetHex.Value);

        foreach (HexCoord hex in line)
        {
            if (hex == origin.Value)
            {
                continue;
            }

            UnitId? occ = ctx.Battle.Grid.GetOccupant(hex);
            if (!occ.HasValue)
            {
                continue;
            }

            Unit? victim = ctx.Battle.GetUnit(occ.Value);
            if (victim is not null && victim.IsAlive && victim.Faction == enemyFaction)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
                if (spec.Status.HasValue && spec.StatusStacks > 0 && victim.IsAlive)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, spec.Status.Value, spec.StatusStacks);
                }
            }
        }
    }
}
