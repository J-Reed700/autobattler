using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// How far away the nearest of a group of units stands, footprints counted, from a hex or from another unit. The
/// nearest of no units has no distance, so asking it of an empty group is a fault rather than an endless distance; a
/// caller to whom an empty group means something says so itself.
/// </summary>
internal static class NearestUnitDistance
{
    /// <summary>The distance from <paramref name="hex"/> to the nearest hex any of <paramref name="units"/> covers.</summary>
    /// <exception cref="ArgumentException"><paramref name="units"/> is empty.</exception>
    public static int From(HexCoord hex, IReadOnlyList<PositionedUnit> units)
    {
        RequireAny(units);
        int nearest = units[0].DistanceTo(hex);
        for (int i = 1; i < units.Count; i++)
        {
            nearest = Math.Min(nearest, units[i].DistanceTo(hex));
        }

        return nearest;
    }

    /// <summary>The distance between <paramref name="unit"/> and the nearest of <paramref name="units"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="units"/> is empty.</exception>
    public static int From(PositionedUnit unit, IReadOnlyList<PositionedUnit> units)
    {
        RequireAny(units);
        int nearest = unit.DistanceTo(units[0]);
        for (int i = 1; i < units.Count; i++)
        {
            nearest = Math.Min(nearest, unit.DistanceTo(units[i]));
        }

        return nearest;
    }

    private static void RequireAny(IReadOnlyList<PositionedUnit> units)
    {
        ArgumentNullException.ThrowIfNull(units);
        if (units.Count == 0)
        {
            throw new ArgumentException("The nearest of no units has no distance.", nameof(units));
        }
    }
}
