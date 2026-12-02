namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The most hurt unit on the side: the one with the lowest share of its Max HP left, shield aside. Equal shares go to
/// the lower ID, so a unit at full HP is chosen only when none on the side is hurt. The source is a candidate like
/// any other unit on its side.
/// </summary>
public sealed record LowestHealthRatioSelector(TargetSide Side) : TargetSelector;
