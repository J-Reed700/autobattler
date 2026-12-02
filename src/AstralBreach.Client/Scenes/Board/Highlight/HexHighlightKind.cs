namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>Why a hex is lit for the player's current selection.</summary>
internal enum HexHighlightKind
{
    None,
    ValidTarget,
    Promote,
    CommanderStep,
    Reposition,
    RepositionSwap
}
