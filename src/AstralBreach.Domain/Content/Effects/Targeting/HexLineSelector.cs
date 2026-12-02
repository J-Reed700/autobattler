namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side standing on the hex line from the source unit to the target hex (or the primary
/// target's hex), nearest first, excluding the source's own hex. With a Reach, the line stops that many hexes from
/// the source; without one, it runs all the way to the target. Each hex is checked when the line reaches it, so a
/// unit pushed onto a later hex is hit there.
/// </summary>
public sealed record HexLineSelector(TargetSide Side, int? Reach) : TargetSelector;
