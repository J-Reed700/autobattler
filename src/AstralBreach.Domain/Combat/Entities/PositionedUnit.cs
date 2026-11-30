using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>A unit together with the hex it stands on.</summary>
public readonly record struct PositionedUnit(Unit Unit, HexCoord Pos)
{
    public Unit Unit { get; } = Unit ?? throw new ArgumentNullException(nameof(Unit));
}
