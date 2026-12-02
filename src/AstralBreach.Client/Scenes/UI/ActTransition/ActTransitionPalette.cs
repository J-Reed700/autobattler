using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The act transition's own colors, and the colors its view models ask for by tone.</summary>
internal static class ActTransitionPalette
{
    /// <summary>An unclaimed relic dossier: the base surface, letting a little more of the backdrop through.</summary>
    public static readonly Color DossierFill = new(AstralPalette.SurfaceBase, 0.86f);

    /// <summary>The tint that dims a relic dossier once another relic is claimed.</summary>
    public static readonly Color DimmedTint = new(0.68f, 0.70f, 0.76f, 0.68f);

    /// <summary>The <see cref="AstralPalette"/> color a view model asked for by <paramref name="tone"/>.</summary>
    public static Color Of(TransitionTone tone) => tone switch
    {
        TransitionTone.HpGreen => AstralPalette.HpGreen,
        TransitionTone.EnemyAccent => AstralPalette.EnemyAccent,
        TransitionTone.TextSecondary => AstralPalette.TextSecondary,
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "The act transition has no color for this tone."),
    };
}
