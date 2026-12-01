using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's own colors, and the colors its view models ask for by tone.</summary>
internal static class RunEndPalette
{
    /// <summary>The summary panel: the base surface, letting a little more of the backdrop through.</summary>
    public static readonly Color PanelFill = new(AstralPalette.SurfaceBase, 0.86f);

    /// <summary>The edge of a lost run's post-mortem: the enemy red, faded.</summary>
    public static readonly Color DefeatDebriefBorder = new(AstralPalette.EnemyAccent, 0.45f);

    /// <summary>The <see cref="AstralPalette"/> color a view model asked for by <paramref name="tone"/>.</summary>
    public static Color Of(RunEndTone tone) => tone switch
    {
        RunEndTone.AccentBrass => AstralPalette.AccentBrass,
        RunEndTone.EnemyAccent => AstralPalette.EnemyAccent,
        RunEndTone.TextPrimary => AstralPalette.TextPrimary,
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "The run end has no color for this tone."),
    };
}
