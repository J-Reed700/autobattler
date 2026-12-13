using System.Collections.Frozen;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// The battle screen's own colors: the tints of its bars and docks, the faction theme, the moment callout's accents,
/// the faded look of a forfeited spoil and a draft card's type line. Shared colors come from <see cref="AstralPalette"/>.
/// </summary>
internal static class BattleScreenPalette
{
    /// <summary>A spoil given up for the other one, faded behind the choice that was made.</summary>
    public static readonly Color ForfeitedSpoil = new(0.60f, 0.62f, 0.68f, 0.72f);

    /// <summary>The top telemetry bar before a commander's faction tints it.</summary>
    public static readonly Color TopBar = Translucent(AstralPalette.SurfaceBase, 0.96f);

    /// <summary>The synergy drawer, a little more see-through than the bars.</summary>
    public static readonly Color SynergyDock = Translucent(AstralPalette.SurfaceBase, 0.84f);

    /// <summary>The bottom command dock.</summary>
    public static readonly Color CommandDock = Translucent(AstralPalette.SurfaceBase, 0.90f);

    /// <summary>A trait row whose synergy isn't active yet.</summary>
    public static readonly Color InactiveTraitRow = Translucent(AstralPalette.SurfaceInset, 0.72f);

    private const float FactionTint = 0.045f;
    private const float FactionBorder = 0.35f;
    private const float PortraitBorderFade = 0.22f;
    private const float CalloutTint = 0.09f;
    private const float CalloutOpacity = 0.93f;
    private const float CalloutBorderFade = 0.30f;
    private const float CalloutUnderlineOpacity = 0.65f;
    private const float CalloutTextLift = 0.30f;
    private const float DraftTypeFade = 0.35f;

    private static readonly FrozenDictionary<BattleTone, Color> ToneColors = new Dictionary<BattleTone, Color>
    {
        [BattleTone.TextPrimary] = AstralPalette.TextPrimary,
        [BattleTone.TextSecondary] = AstralPalette.TextSecondary,
        [BattleTone.TextDim] = AstralPalette.TextDim,
        [BattleTone.AccentBrass] = AstralPalette.AccentBrass,
        [BattleTone.AccentBrassBright] = AstralPalette.AccentBrassBright,
        [BattleTone.EnemyAccent] = AstralPalette.EnemyAccent,
        [BattleTone.HpGreen] = AstralPalette.HpGreen,
        [BattleTone.PlayerAccent] = AstralPalette.PlayerAccent,
        [BattleTone.FluxViolet] = AstralPalette.FluxViolet,
        [BattleTone.ForgeMoltenGold] = AstralPalette.ForgeMoltenGold,
        [BattleTone.SolarAmber] = AstralPalette.SolarAmber,
        [BattleTone.UmbralViolet] = AstralPalette.UmbralViolet,
        [BattleTone.TierApexGold] = AstralPalette.TierApexGold,
        [BattleTone.KineticCrimson] = AstralPalette.KineticCrimson,
        [BattleTone.ShieldCyan] = AstralPalette.ShieldCyan
    }.ToFrozenDictionary();

    /// <summary>The <see cref="AstralPalette"/> color a view model asked for by <paramref name="tone"/>.</summary>
    public static Color Of(BattleTone tone) =>
        ToneColors.TryGetValue(tone, out Color color)
            ? color
            : throw new ArgumentOutOfRangeException(nameof(tone), tone, "The battle screen has no color for this tone.");

    /// <summary>The top bar's background, faintly tinted toward the commander's faction.</summary>
    public static Color TopBarTinted(Color faction) => new(
        Mathf.Lerp(AstralPalette.SurfaceBase.R, faction.R, FactionTint),
        Mathf.Lerp(AstralPalette.SurfaceBase.G, faction.G, FactionTint),
        Mathf.Lerp(AstralPalette.SurfaceBase.B, faction.B, FactionTint),
        TopBar.A);

    /// <summary>The top bar's hairline, drawn toward the commander's faction.</summary>
    public static Color TopBarBorder(Color faction) => AstralPalette.Hairline.Lerp(faction, FactionBorder);

    /// <summary>The commander portrait's frame, the faction's color settled toward the strong hairline.</summary>
    public static Color PortraitBorder(Color faction) => faction.Lerp(AstralPalette.HairlineStrong, PortraitBorderFade);

    /// <summary>A moment callout's panel, the base surface faintly tinted by its accent.</summary>
    public static Color CalloutBackground(Color accent) => new(
        Mathf.Lerp(AstralPalette.SurfaceBase.R, accent.R, CalloutTint),
        Mathf.Lerp(AstralPalette.SurfaceBase.G, accent.G, CalloutTint),
        Mathf.Lerp(AstralPalette.SurfaceBase.B, accent.B, CalloutTint),
        CalloutOpacity);

    /// <summary>A moment callout's border, its accent settled toward the strong hairline.</summary>
    public static Color CalloutBorder(Color accent) => accent.Lerp(AstralPalette.HairlineStrong, CalloutBorderFade);

    /// <summary>A moment callout's lower strip, its accent at partial strength.</summary>
    public static Color CalloutUnderline(Color accent) => Translucent(accent, CalloutUnderlineOpacity);

    /// <summary>A moment callout's headline, its accent lifted toward white.</summary>
    public static Color CalloutText(Color accent) => accent.Lerp(Colors.White, CalloutTextLift);

    /// <summary>A draft card's type line, its card type's color settled toward the secondary text.</summary>
    public static Color DraftTypeLine(Color cardType) => cardType.Lerp(AstralPalette.TextSecondary, DraftTypeFade);

    private static Color Translucent(Color color, float alpha) => new(color.R, color.G, color.B, alpha);
}
