using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// A hex chosen at execution: the hex of the first anchor in FirstOf that has one, else Fallback, else no hex
/// at all.
/// </summary>
public sealed record HexPoint(IReadOnlyList<HexAnchor> FirstOf, HexCoord? Fallback);
