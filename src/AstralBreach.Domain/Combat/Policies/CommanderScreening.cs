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
        int commanderCount = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].Unit.IsCommander)
            {
                commanderCount++;
            }
        }

        if (commanderCount == 0 || commanderCount == enemies.Count)
        {
            return enemies;
        }

        var nonCommanders = new List<PositionedUnit>(enemies.Count - commanderCount);
        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].Unit.IsCommander)
            {
                nonCommanders.Add(enemies[i]);
            }
        }

        return nonCommanders;
    }

    /// <summary>Returns the single Commander in <paramref name="units"/>, or <see langword="null"/> if none is present.</summary>
    public static PositionedUnit? FindCommander(IReadOnlyList<PositionedUnit> units)
    {
        PositionedUnit? found = null;
        for (int i = 0; i < units.Count; i++)
        {
            if (units[i].Unit.IsCommander)
            {
                if (found.HasValue)
                {
                    throw new InvalidOperationException("More than one Commander is present.");
                }

                found = units[i];
            }
        }

        return found;
    }

    public static IReadOnlyList<Unit> FilterUnits(Unit? actor, IReadOnlyList<Unit> enemies)
    {
        if (actor?.TargetingPriority == TargetingPriority.CommanderHunter)
        {
            return enemies;
        }

        int commanderCount = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].IsCommander)
            {
                commanderCount++;
            }
        }

        if (commanderCount == 0 || commanderCount == enemies.Count)
        {
            return enemies;
        }

        var nonCommanders = new List<Unit>(enemies.Count - commanderCount);
        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].IsCommander)
            {
                nonCommanders.Add(enemies[i]);
            }
        }

        return nonCommanders;
    }
}
