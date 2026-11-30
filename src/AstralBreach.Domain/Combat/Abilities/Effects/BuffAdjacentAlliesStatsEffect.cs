using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffAdjacentAlliesStatsEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_adjacent_allies_stats";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Range);
        if (!origin.HasValue || (bonusAttack == 0 && bonusFlux == 0))
        {
            return;
        }

        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.BuffUnitStats(ally!.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux);
        }
    }
}
