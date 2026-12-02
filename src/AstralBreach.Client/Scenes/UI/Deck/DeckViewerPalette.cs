using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The deck viewer's own colors, beside the ones it shares through <see cref="AstralPalette"/>.</summary>
internal static class DeckViewerPalette
{
    /// <summary>The scrim the drawer lays over the screen behind it.</summary>
    public static readonly Color BackdropScrim = new(8f / 255f, 10f / 255f, 14f / 255f, 0.82f);

    /// <summary>The drawer's fill: the base surface at 90% opacity, a touch more solid than the other screens' panels.</summary>
    public static readonly Color DrawerFill = new(AstralPalette.SurfaceBase, 0.90f);

    /// <summary>The tint that dims a cosmetic the player hasn't unlocked yet.</summary>
    public static readonly Color LockedTrophyTint = new(0.68f, 0.70f, 0.76f, 0.72f);
}
