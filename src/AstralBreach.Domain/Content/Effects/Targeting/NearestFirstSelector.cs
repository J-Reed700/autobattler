namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side, nearest to Center first; ties and units off the board go by ID.
/// </summary>
public sealed record NearestFirstSelector(TargetSide Side, HexPoint Center) : TargetSelector;
