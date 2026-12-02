using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>
/// The colors a lit hex shows: the glow of its slab, and the hovered cue naming what a click there does. A promotion
/// glows gold on the slab but names itself in brass, like a swap; the palette's brass is its gold for now, so the two
/// look the same.
/// </summary>
internal readonly record struct HexHighlightColors(Color Slab, Color Cue)
{
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="highlight"/> is <see cref="HexHighlightKind.None"/>, which lights nothing.</exception>
    public static HexHighlightColors For(HexHighlightKind highlight) => highlight switch
    {
        HexHighlightKind.ValidTarget => new(AstralPalette.PlayerAccent, AstralPalette.PlayerAccent),
        HexHighlightKind.Reposition => new(AstralPalette.PlayerAccent, AstralPalette.PlayerAccent),
        HexHighlightKind.Promote => new(AstralPalette.Gold, AstralPalette.AccentBrass),
        HexHighlightKind.RepositionSwap => new(AstralPalette.AccentBrass, AstralPalette.AccentBrass),
        HexHighlightKind.CommanderStep => new(AstralPalette.HpGreen, AstralPalette.HpGreen),
        _ => throw new ArgumentOutOfRangeException(nameof(highlight), highlight, "Only a lit hex has highlight colors.")
    };
}
