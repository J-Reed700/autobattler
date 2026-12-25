using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat;

/// <summary>Read-only lookup of a battle's units and the living units standing beside a hex.</summary>
public interface IUnitQueryContext
{
    /// <summary>The unit with <paramref name="id"/>, alive or dead.</summary>
    /// <exception cref="KeyNotFoundException">The battle never gave out <paramref name="id"/>.</exception>
    Unit GetUnit(UnitId id);

    /// <summary>The living units of <paramref name="faction"/> on the six hexes around <paramref name="hex"/>, in id order.</summary>
    IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction);
}
