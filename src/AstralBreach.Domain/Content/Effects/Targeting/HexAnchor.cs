namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// A hex an effect can be anchored at. An anchor has no hex when what it names is absent or off the board.
/// </summary>
public enum HexAnchor
{
    /// <summary>The hex the card or ability was aimed at.</summary>
    TargetHex,

    /// <summary>The hex the effect comes from: the one its caller supplied, else the source unit's hex.</summary>
    SourceHex,

    /// <summary>The primary target's hex.</summary>
    PrimaryTarget,

    /// <summary>The acting faction's commander's hex.</summary>
    Commander
}
