using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ApplyStatusAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        if (!origin.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && origin.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit enemy in enemies)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}
