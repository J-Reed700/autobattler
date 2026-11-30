using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantManaAdjacentAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_mana_adjacent_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction && u.Stats.MaxMana > 0)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally!.Id, spec.Amount);
        }
    }
}
