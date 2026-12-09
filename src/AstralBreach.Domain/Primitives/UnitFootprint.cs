namespace AstralBreach.Domain.Primitives;

/// <summary>
/// How many hexes a unit occupies on the battlefield, anchored at its position hex.
/// </summary>
public enum UnitFootprint
{
    /// <summary>One hex at the anchor.</summary>
    Single = 0,

    /// <summary>Four contiguous hexes forming a compact diamond with ten surrounding neighbor hexes.</summary>
    ColossalDiamond = 1,

    /// <summary>Seven contiguous hexes: the anchor plus all six axial neighbors, surrounded by twelve outer hexes.</summary>
    LeviathanRing = 2
}
