using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The side's living units on the six hexes around the centre, in ID order.</summary>
internal sealed class AdjacentChooser : TargetChooser<AdjacentSelector>
{
    protected override IEnumerable<Unit> Choose(AdjacentSelector selector, StepRun run)
    {
        if (run.Resolve(selector.Center) is not HexCoord center)
        {
            return [];
        }

        IBattleCombatContext battle = run.Battle;
        Faction faction = run.Context.FactionOf(selector.Side);
        return
        [
            .. battle.Grid.GetValidNeighbors(center)
                .Select(hex => battle.Grid.GetOccupant(hex) is UnitId id ? battle.GetUnit(id) : null)
                .OfType<Unit>()
                .Where(unit => unit.IsAlive && unit.Faction == faction)
                .OrderBy(unit => unit.Id),
        ];
    }
}
