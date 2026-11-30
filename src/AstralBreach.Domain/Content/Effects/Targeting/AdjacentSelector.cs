namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side standing on one of the board hexes next to Center, in ID order.
/// </summary>
public sealed record AdjacentSelector(TargetSide Side, HexPoint Center) : TargetSelector;
