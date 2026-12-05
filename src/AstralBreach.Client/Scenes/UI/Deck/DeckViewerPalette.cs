using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The deck viewer's own colors, beside the ones it shares through <see cref="AstralPalette"/>.</summary>
internal static class DeckViewerPalette
{
    /// <summary>The drawer's fill: the base surface at 90% opacity, a touch more solid than the other screens' panels.</summary>
    public static readonly Color DrawerFill = new(AstralPalette.SurfaceBase, 0.90f);
}
