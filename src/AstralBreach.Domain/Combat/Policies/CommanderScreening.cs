using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Keeps Commanders shielded behind living allied defenders for all non-<see cref="TargetingPriority.CommanderHunter"/>
/// attackers, shared by combat targeting and ability target choosers.
/// </summary>
internal static class CommanderScreening
{
    public static IReadOnlyList<PositionedUnit> Filter(Unit? actor, IReadOnlyList<PositionedUnit> enemies)
    {
        if (actor?.TargetingPriority == TargetingPriority.CommanderHunter)
        {
            return enemies;
        }

        return FilterNonCommanders(enemies);
    }

    /// <summary>Returns non-Commander units from <paramref name="enemies"/> when any exist, falling back to <paramref name="enemies"/> only when none remain.</summary>
    public static IReadOnlyList<PositionedUnit> FilterNonCommanders(IReadOnlyList<PositionedUnit> enemies)
    {
        List<PositionedUnit> nonCommanders = enemies.Where(e => !e.Unit.IsCommander).ToList();
        return nonCommanders.Count > 0 ? nonCommanders : enemies;
    }

    /// <summary>Returns the single Commander in <paramref name="units"/>, or <see langword="null"/> if none is present.</summary>
    public static PositionedUnit? FindCommander(IReadOnlyList<PositionedUnit> units) =>
        units.Where(u => u.Unit.IsCommander).Cast<PositionedUnit?>().SingleOrDefault();

    public static IReadOnlyList<Unit> FilterUnits(Unit? actor, IReadOnlyList<Unit> enemies)
    {
        if (actor?.TargetingPriority == TargetingPriority.CommanderHunter)
        {
            return enemies;
        }

        List<Unit> nonCommanders = enemies.Where(e => !e.IsCommander).ToList();
        return nonCommanders.Count > 0 ? nonCommanders : enemies;
    }
}
