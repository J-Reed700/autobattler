using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Narrows a choice among enemies to the ones in reach, so a unit acts on what it can hit now.</summary>
internal static class ReachPreference
{
    /// <summary>The enemies <paramref name="inReach"/> accepts, or every one of them when it accepts none.</summary>
    public static IReadOnlyList<PositionedUnit> InReachOrAll(IReadOnlyList<PositionedUnit> enemies, Func<PositionedUnit, bool> inReach)
    {
        List<PositionedUnit>? reachable = null;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (inReach(enemies[i]))
            {
                reachable ??= new List<PositionedUnit>(enemies.Count);
                reachable.Add(enemies[i]);
            }
        }

        return reachable is { Count: > 0 } ? reachable : enemies;
    }
}
