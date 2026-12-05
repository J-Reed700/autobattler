using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The side's living unit with the least health plus shield, screening enemy Commanders behind allies.</summary>
internal sealed class LowestHealthChooser : TargetChooser<LowestHealthSelector>
{
    protected override IEnumerable<Unit> Choose(LowestHealthSelector selector, StepRun run)
    {
        Faction side = run.Context.FactionOf(selector.Side);
        if (selector.Side != TargetSide.Enemies)
        {
            return IfAlive(UnitQueries.LowestHealth(run.Battle, side));
        }

        IReadOnlyList<Unit> pool = CommanderScreening.FilterUnits(run.Context.SourceUnit, run.Battle.GetAliveUnits(side));
        return IfAlive(pool.OrderBy(unit => unit.CurrentHp + unit.Shield).ThenBy(unit => unit.Id).FirstOrDefault());
    }
}
