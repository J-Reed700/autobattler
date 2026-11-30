using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class PullAllEnemiesToCenterEffect : IAbilityEffectHandler
{
    public string EffectKey => "pull_all_enemies_to_center";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord center = ctx.TargetHex
            ?? ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(3, 2);

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int pullSteps = Math.Max(1, spec.Range);
        int damage = Math.Max(0, AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit));

        List<Unit> enemies = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(e =>
            {
                HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                return p.HasValue ? center.DistanceTo(p.Value) : int.MaxValue;
            })
            .ThenBy(e => e.Id)
            .ToList();

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            ctx.Battle.PullUnitToward(enemy.Id, center, pullSteps);
            if (enemy.IsAlive)
            {
                AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, damage);
            }
        }
    }
}
