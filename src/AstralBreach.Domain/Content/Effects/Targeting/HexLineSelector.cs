namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side standing on the hex line from the source unit to the target hex (or the primary
/// target's hex), nearest first, excluding the source's own hex. Each hex is checked when the line reaches it,
/// so a unit pushed onto a later hex is hit there.
/// </summary>
public sealed record HexLineSelector(TargetSide Side) : TargetSelector;
