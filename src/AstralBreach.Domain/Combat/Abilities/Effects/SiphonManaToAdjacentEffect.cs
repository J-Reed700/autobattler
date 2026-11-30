using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class SiphonManaToAdjacentEffect : IAbilityEffectHandler
{
    public string EffectKey => "siphon_mana_to_adjacent";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        double drained = ctx.Battle.DrainMana(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Amount);
        double grant = Math.Max(drained, spec.Amount * 0.5);

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord? anchor = commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : ctx.TargetHex;
        if (!anchor.HasValue)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u => u.Stats.MaxMana > 0)
            .OrderBy(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue ? anchor.Value.DistanceTo(pos.Value) : int.MaxValue;
            })
            .ThenBy(u => u.Id)
            .Take(2)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, grant);
        }
    }
}
