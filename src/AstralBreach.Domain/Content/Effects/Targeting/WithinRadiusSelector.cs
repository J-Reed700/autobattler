namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side within Radius hexes of Center, in ID order. Nobody when Center has no hex.
/// </summary>
public sealed record WithinRadiusSelector(TargetSide Side, HexPoint Center, int Radius) : TargetSelector;
