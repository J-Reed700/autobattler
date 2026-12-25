using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The unit each side's Swarm synergy leaves where one of the side's units falls, named by the units' own data.</summary>
public static class SwarmSummonUnits
{
    /// <summary>The units among <paramref name="units"/> that state they are <paramref name="side"/>'s swarm summon, by id.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is not a <see cref="Faction"/> member.</exception>
    public static IReadOnlyList<UnitDefinition> NamedFor(IEnumerable<UnitDefinition> units, Faction side)
    {
        ArgumentNullException.ThrowIfNull(units);
        if (!Enum.IsDefined(side))
        {
            throw new ArgumentOutOfRangeException(nameof(side), side, "Undefined faction.");
        }

        return [.. units.Where(unit => unit.Profile.SwarmSummonFor == side).OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)];
    }

    /// <summary>The one unit among <paramref name="units"/> that states it is <paramref name="side"/>'s swarm summon.</summary>
    /// <exception cref="InvalidOperationException">No unit, or more than one, states it.</exception>
    public static UnitDefinition Of(IEnumerable<UnitDefinition> units, Faction side)
    {
        IReadOnlyList<UnitDefinition> named = NamedFor(units, side);
        return named.Count switch
        {
            1 => named[0],
            0 => throw new InvalidOperationException($"The units name no swarm summon for the {side} side."),
            _ => throw new InvalidOperationException(
                $"The units name {named.Count} swarm summons for the {side} side: {string.Join(", ", named.Select(unit => unit.Id.Value))}."),
        };
    }
}
