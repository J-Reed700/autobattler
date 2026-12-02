using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The unit inspector's own colors.</summary>
internal static class DossierPalette
{
    /// <summary>The dossier's matte obsidian backdrop: the base surface, nearly opaque.</summary>
    public static readonly Color Backdrop = new(AstralPalette.SurfaceBase, 0.94f);

    /// <summary>The left edge of a sub card tinted by <paramref name="accent"/>.</summary>
    public static Color SubCardEdge(Color accent) => new(
        Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.55f),
        Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.55f),
        Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.55f),
        0.90f);

    /// <summary>The left edge of an armament's card tinted by <paramref name="accent"/>, stronger than a sub card's.</summary>
    public static Color ArmamentEdge(Color accent) => new(
        Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.65f),
        Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.65f),
        Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.65f),
        0.94f);

    /// <summary>The muted title of a sub card tinted by <paramref name="accent"/>.</summary>
    public static Color SubCardTitle(Color accent) => accent.Lerp(AstralPalette.TextPrimary, 0.40f);

    /// <summary>The muted title of an armament's card, and the text of a badge, tinted by <paramref name="accent"/>.</summary>
    public static Color AccentInk(Color accent) => accent.Lerp(AstralPalette.TextPrimary, 0.45f);
}
