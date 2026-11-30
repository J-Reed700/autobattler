using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantShieldAdjacentAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_adjacent_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally!.Id, amount);
        }
    }
}
