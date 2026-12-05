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
        if (actor?.Definition.Profile.TargetingPriority == TargetingPriority.CommanderHunter)
        {
            return enemies;
        }

        List<PositionedUnit> nonCommanders = enemies.Where(e => !e.Unit.IsCommander).ToList();
        return nonCommanders.Count > 0 ? nonCommanders : enemies;
    }

    public static IReadOnlyList<Unit> FilterUnits(Unit? actor, IReadOnlyList<Unit> enemies)
    {
        if (actor?.Definition.Profile.TargetingPriority == TargetingPriority.CommanderHunter)
        {
            return enemies;
        }

        List<Unit> nonCommanders = enemies.Where(e => !e.IsCommander).ToList();
        return nonCommanders.Count > 0 ? nonCommanders : enemies;
    }
}
