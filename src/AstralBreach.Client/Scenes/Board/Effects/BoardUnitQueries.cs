using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>What effects and the overlay ask of the board's units, answered from the lookups of <see cref="IBoardUnits"/>.</summary>
internal static class BoardUnitQueries
{
    /// <summary>
    /// Finds a unit with a standee, where the standee stands and on its snapshot's hex, or one whose standee was just
    /// removed, where it fell and on the hex beneath.
    /// </summary>
    public static bool TryLocate(this IBoardUnits units, UnitId id, out UnitLocation location)
    {
        if (units.TryGetStandee(id, out BoardUnit unit))
        {
            location = new UnitLocation(unit.Position, unit.Snapshot.Position, unit.Snapshot.Footprint);
            return true;
        }

        if (units.TryGetRemoved(id, out RemovedUnit removed))
        {
            location = new UnitLocation(removed.Position, units.Space.World3DToHex(removed.Position), removed.Footprint);
            return true;
        }

        location = default;
        return false;
    }

    /// <summary>Whether <paramref name="from"/> and <paramref name="target"/> occupy adjacent hexes, accounting for multi-hex footprints.</summary>
    public static bool AreAdjacent(BoardUnit from, UnitLocation target) =>
        UnitFootprints.DistanceBetween(from.Snapshot.Footprint, from.Snapshot.Position, target.Footprint, target.Hex) <= 1;

    /// <summary>Whether the unit's standee was just removed and showed a large unit or a hero.</summary>
    public static bool WasHighValue(this IBoardUnits units, UnitId id) =>
        units.TryGetRemoved(id, out RemovedUnit removed) && removed.IsHighValue;

    /// <summary>Where the unit is, or the floor of <paramref name="fallback"/> when the board doesn't know.</summary>
    public static Vector3 LocateOr(this IBoardUnits units, UnitId id, HexCoord fallback) =>
        units.TryLocate(id, out UnitLocation location) ? location.Position : units.Space.FloorOf(fallback);
}
