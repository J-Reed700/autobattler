using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>The anomaly shrine's own colors, and the colors its view models ask for by tone.</summary>
internal static class AnomalyShrinePalette
{
    /// <summary>The shrine panel: the base surface, letting a little of the backdrop through.</summary>
    public static readonly Color PanelFill = new(AstralPalette.SurfaceBase, 0.88f);

    /// <summary>The shrine's muted amethyst/brass accent, on its strip, emblem and eyebrow.</summary>
    public static readonly Color Accent = AstralPalette.FluxViolet.Lerp(AstralPalette.AccentBrass, 0.45f);

    /// <summary>The tint that greys out a choice the run can't afford.</summary>
    public static readonly Color UnaffordableTint = new(0.65f, 0.67f, 0.72f, 0.62f);

    /// <summary>The <see cref="AstralPalette"/> color a view model asked for by <paramref name="tone"/>.</summary>
    public static Color Of(ShrineTone tone) => tone switch
    {
        ShrineTone.HpGreen => AstralPalette.HpGreen,
        ShrineTone.HpRed => AstralPalette.HpRed,
        ShrineTone.AccentBrass => AstralPalette.AccentBrass,
        ShrineTone.FluxViolet => AstralPalette.FluxViolet,
        ShrineTone.PlayerAccent => AstralPalette.PlayerAccent,
        ShrineTone.ShieldCyan => AstralPalette.ShieldCyan,
        ShrineTone.EnemyAccent => AstralPalette.EnemyAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "The shrine has no color for this tone."),
    };
}
