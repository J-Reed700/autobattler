using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The title's own colors.</summary>
internal static class TitlePalette
{
    /// <summary>The scrim behind the run codex and the hero wardrobe, all but hiding the title under them.</summary>
    public static readonly Color ModalScrim = new(0.015f, 0.018f, 0.028f, 0.86f);

    /// <summary>The tint over a locked trophy's card in the wardrobe, greying and fading it.</summary>
    public static readonly Color LockedTrophyTint = new(0.68f, 0.70f, 0.76f, 0.72f);

    /// <summary>The breach depth badge's border between the shallowest and the deepest depth: the hairline warmed toward brass.</summary>
    public static readonly Color BreachedDepthBorder = AstralPalette.Hairline.Lerp(AstralPalette.AccentBrass, 0.45f);

    /// <summary>The breach depth badge's border at the deepest depth: the hairline reddened toward the enemy's accent.</summary>
    public static readonly Color DeepestDepthBorder = AstralPalette.Hairline.Lerp(AstralPalette.EnemyAccent, 0.55f);
}
