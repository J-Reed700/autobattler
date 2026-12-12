using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Narrows a choice among enemies to the ones in reach, so a unit acts on what it can hit now.</summary>
internal static class ReachPreference
{
    /// <summary>The enemies <paramref name="inReach"/> accepts, or every one of them when it accepts none.</summary>
    public static IReadOnlyList<PositionedUnit> InReachOrAll(IReadOnlyList<PositionedUnit> enemies, Func<PositionedUnit, bool> inReach)
    {
        List<PositionedUnit> reachable = enemies.Where(inReach).ToList();
        return reachable.Count > 0 ? reachable : enemies;
    }
}
