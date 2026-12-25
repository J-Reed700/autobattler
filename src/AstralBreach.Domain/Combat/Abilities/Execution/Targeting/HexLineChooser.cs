using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>
/// The side's living units on the line from the source unit to the target hex (else the primary target), nearest
/// the source first, and no further from the source than the selector's reach when it has one. Each hex is looked
/// at only when the step reaches it, so a unit moved onto the line by an earlier hit is hit too. Without both ends,
/// or when they are the same hex, nobody.
/// </summary>
internal sealed class HexLineChooser : TargetChooser<HexLineSelector>
{
    protected override IEnumerable<Unit> Choose(HexLineSelector selector, StepRun run)
    {
        EffectContext context = run.Context;
        HexCoord? origin = context.PositionOf(context.SourceUnit);
        HexCoord? end = context.TargetHex ?? context.PositionOf(context.PrimaryTarget);
        if (origin is not HexCoord from || end is not HexCoord to || from == to)
        {
            return [];
        }

        int reach = selector.Reach ?? from.DistanceTo(to);
        return Along(run, from, to, reach, context.FactionOf(selector.Side));
    }

    private static IEnumerable<Unit> Along(StepRun run, HexCoord from, HexCoord to, int reach, Faction faction)
    {
        var seen = new HashSet<UnitId>();
        UnitId? sourceId = run.Context.SourceId;
        List<HexCoord> line = HexLineGeometry.Trace(from, to, reach);
        for (int i = 0; i < line.Count; i++)
        {
            if (run.Battle.Grid.GetOccupant(line[i]) is UnitId id &&
                id != sourceId &&
                seen.Add(id) &&
                run.Battle.GetUnit(id) is { IsAlive: true } unit && unit.Faction == faction)
            {
                yield return unit;
            }
        }
    }
}
