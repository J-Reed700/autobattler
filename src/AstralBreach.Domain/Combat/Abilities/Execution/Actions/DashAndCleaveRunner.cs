using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// The target dashes toward the enemy nearest it, then hits every living enemy around where it stops and knocks
/// the first of them that survives away. The dasher, not the source, is the attacker.
/// </summary>
internal sealed class DashAndCleaveRunner : ActionRunner<DashAndCleaveAction>
{
    protected override void Apply(DashAndCleaveAction action, StepRun run, Unit target)
    {
        IBattleCombatContext battle = run.Battle;
        if (battle.Grid.GetUnitPosition(target.Id) is not HexCoord start)
        {
            return;
        }

        Faction enemies = run.Context.EnemyFaction;
        Unit? nearest = UnitQueries.NearestFirst(battle, enemies, start).FirstOrDefault();
        if (nearest is not null && battle.Grid.GetUnitPosition(nearest.Id).HasValue)
        {
            HexCoord enemyHex = battle.Grid.OccupiedHexesOf(nearest.Id)
                .OrderBy(hex => start.DistanceTo(hex))
                .ThenBy(hex => hex)
                .First();
            battle.TryDashUnitToward(target.Id, enemyHex, action.DashDistance);
        }

        if (battle.Grid.GetUnitPosition(target.Id) is not HexCoord stop)
        {
            return;
        }

        List<Unit> cleaved = UnitQueries.WithinRadius(battle, enemies, stop, action.CleaveRadius);
        foreach (Unit enemy in cleaved.Where(enemy => enemy.IsAlive))
        {
            run.Strike(target.Id, enemy, run.Evaluate(action.Damage, enemy), action.DamageType);
        }

        if (cleaved.FirstOrDefault(enemy => enemy.IsAlive) is Unit knocked)
        {
            KnockBack(action, run, target, knocked, stop);
        }
    }

    private static void KnockBack(DashAndCleaveAction action, StepRun run, Unit dasher, Unit knocked, HexCoord stop) =>
        run.Battle.KnockbackUnit(
            dasher.Id,
            knocked.Id,
            stop,
            action.KnockbackDistance,
            run.Evaluate(action.Damage, knocked),
            action.CollisionStatus?.Status,
            action.CollisionStatus?.Stacks ?? 0);
}
