using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>The bark toasts' own colors, each tinted by the speaker's accent.</summary>
internal static class BarkPalette
{
    /// <summary>The toast's fill: the base surface, faintly tinted by <paramref name="accent"/>.</summary>
    public static Color PanelFill(Color accent) => new(
        Mathf.Lerp(AstralPalette.SurfaceBase.R, accent.R, 0.06f),
        Mathf.Lerp(AstralPalette.SurfaceBase.G, accent.G, 0.06f),
        Mathf.Lerp(AstralPalette.SurfaceBase.B, accent.B, 0.06f),
        0.94f);

    /// <summary>The toast's border, between the strong hairline and <paramref name="accent"/>.</summary>
    public static Color PanelBorder(Color accent) => AstralPalette.HairlineStrong.Lerp(accent, 0.55f);

    /// <summary>The portrait frame's border: <paramref name="accent"/>, toned toward the strong hairline.</summary>
    public static Color PortraitBorder(Color accent) => accent.Lerp(AstralPalette.HairlineStrong, 0.25f);

    /// <summary>The speaker tag's ink: <paramref name="accent"/>, lifted toward the primary text.</summary>
    public static Color SpeakerInk(Color accent) => accent.Lerp(AstralPalette.TextPrimary, 0.18f);

    /// <summary>The toast's modulate at opacity <paramref name="alpha"/>.</summary>
    public static Color Fade(float alpha) => new(1.0f, 1.0f, 1.0f, alpha);
}
