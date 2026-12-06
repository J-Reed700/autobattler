using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>
/// The units the board shows: those with a standee, and those whose standee the latest snapshot removed, which effects
/// for the same batch of events still find where they fell. <see cref="BoardUnitQueries"/> answers what effects and the
/// overlay ask of them from these lookups alone.
/// </summary>
internal interface IBoardUnits
{
    /// <summary>The coordinate space of the battle's active board layout.</summary>
    BoardSpace Space { get; }

    /// <summary>The units with a standee, in no set order.</summary>
    IEnumerable<BoardUnit> Standees { get; }

    bool TryGetStandee(UnitId id, out BoardUnit unit);

    /// <summary>Where floating text over the unit's standee starts.</summary>
    /// <exception cref="KeyNotFoundException">The unit has no standee.</exception>
    Vector3 HeadOf(UnitId id);

    /// <summary>Finds a unit whose standee the latest snapshot removed.</summary>
    bool TryGetRemoved(UnitId id, out RemovedUnit unit);
}
