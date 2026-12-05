using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Monolith Tactical ("Astral Breach") design system facade delegating theme, panel styles,
/// typography, buttons, chrome builders, and cosmetic showcases to focused helpers.
/// </summary>
public static class AstralUiKit
{
    public static Theme BuildGlobalTheme() => UiThemeBuilder.BuildGlobalTheme();

    public static void StyleDisplayLabel(
        Label label,
        int fontSize,
        Color? color = null,
        bool bold = false,
        int letterSpacing = 1)
    {
        Font baseFont = bold ? ClientFonts.DisplayBoldFont : ClientFonts.DisplayFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);
        label.AddThemeFontOverride("font", letterSpacing != 0
            ? new FontVariation { BaseFont = baseFont, SpacingGlyph = letterSpacing }
            : baseFont);
    }

    public static void StyleMonoLabel(
        Label label,
        int fontSize,
        Color? color = null,
        bool bold = false,
        int letterSpacing = 0)
    {
        Font baseFont = bold ? ClientFonts.MonoBoldFont : ClientFonts.MonoFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);
        label.AddThemeFontOverride("font", letterSpacing != 0
            ? new FontVariation { BaseFont = baseFont, SpacingGlyph = letterSpacing }
            : baseFont);
    }

    public static void StyleBodyLabel(Label label, int fontSize, Color? color = null, bool semiBold = false)
    {
        Font baseFont = semiBold ? ClientFonts.BodySemiBoldFont : ClientFonts.BodyFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);
        label.AddThemeFontOverride("font", baseFont);
    }

    public static void StyleEyebrowLabel(Label label, Color? color = null, int fontSize = 10)
    {
        label.Text = (label.Text ?? string.Empty).Trim().ToUpperInvariant();
        StyleMonoLabel(label, fontSize, color ?? AstralPalette.TextDim, bold: true, letterSpacing: 2);
    }

    public static StyleBoxFlat MakeTacticalPanel(
        Color? bg = null,
        Color? border = null,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10) =>
        UiPanelStyles.MakeTacticalPanel(bg, border, cornerRadius, borderWidth, shadowSize);

    public static StyleBoxFlat MakeAccentCardStyle(
        Color accent,
        bool selected = false,
        Color? bg = null,
        int cornerRadius = 3) =>
        UiPanelStyles.MakeAccentCardStyle(accent, selected, bg, cornerRadius);

    public static StyleBoxFlat MakeInsetTrayStyle(Color? border = null, int cornerRadius = 2) =>
        UiPanelStyles.MakeInsetTrayStyle(border, cornerRadius);

    public static StyleBoxFlat MakeGlassCardStyle(
        Color bg,
        Color border,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10,
        Color? shadowColor = null) =>
        UiPanelStyles.MakeGlassCardStyle(bg, border, cornerRadius, borderWidth, shadowSize, shadowColor);

    public static StyleBoxFlat MakeElevatedHeaderStyle(Color accent, int cornerRadius = 2) =>
        UiPanelStyles.MakeElevatedHeaderStyle(accent, cornerRadius);

    public static StyleBoxFlat MakePillStyle(Color accent, float bgAlpha = 0.22f, int cornerRadius = 2) =>
        UiPanelStyles.MakePillStyle(accent, bgAlpha, cornerRadius);

    public static PanelContainer CreateBadge(string text, Color accent, int fontSize = 10, string? tooltip = null) =>
        UiChromeBuilders.CreateBadge(text, accent, fontSize, tooltip);

    public static ColorRect CreateAccentStrip(Color color, float thickness = 2.0f, bool vertical = false) =>
        UiChromeBuilders.CreateAccentStrip(color, thickness, vertical);

    public static ColorRect CreateVerticalRule(float height = 24.0f, Color? color = null) =>
        UiChromeBuilders.CreateVerticalRule(height, color);

    public static VBoxContainer CreateTelemetryCell(
        string eyebrow,
        string initialValue,
        out Label valueLabel,
        Color? valueColor = null,
        int valueFontSize = 14) =>
        UiChromeBuilders.CreateTelemetryCell(eyebrow, initialValue, out valueLabel, valueColor, valueFontSize);

    public static Button CreatePrimaryButton(string text, float minHeight = 44.0f, int fontSize = 14) =>
        UiButtonFactory.CreateActionButton(text, AstralPalette.AccentBrass, minHeight, fontSize, primary: true);

    public static Button CreateSecondaryButton(string text, float minHeight = 38.0f, int fontSize = 13) =>
        UiButtonFactory.CreateActionButton(text, AstralPalette.HairlineStrong, minHeight, fontSize, primary: false);

    public static Button CreateGhostButton(string text, float minHeight = 34.0f, int fontSize = 12) =>
        UiButtonFactory.CreateGhostButton(text, minHeight, fontSize);

    public static void ApplySegmentedState(Button btn, bool active, Color? activeAccent = null) =>
        UiButtonFactory.ApplySegmentedState(btn, active, activeAccent);

    public static Button CreateActionButton(
        string text,
        Color accent,
        float minHeight = 40.0f,
        int fontSize = 13,
        bool primary = false) =>
        UiButtonFactory.CreateActionButton(text, accent, minHeight, fontSize, primary);

    public static HBoxContainer CreateFiligreeDivider(Color accent, float alpha = 0.45f) =>
        UiChromeBuilders.CreateFiligreeDivider(accent, alpha);

    public static VBoxContainer CreateSectionHeader(string eyebrow, string title, Color accent) =>
        UiChromeBuilders.CreateSectionHeader(eyebrow, title, accent);

    public static Control CreateBackdropLayer(ArtLibrary art, string backdropKey, Color fallbackColor, float scrimAlpha = 0.54f) =>
        UiChromeBuilders.CreateBackdropLayer(art, backdropKey, fallbackColor, scrimAlpha);

    /// <summary>
    /// Adds a hidden, full-screen modal overlay called <paramref name="name"/> to <paramref name="host"/>, drawn at
    /// <paramref name="zIndex"/>. It stops the mouse and carries a scrim of <paramref name="scrimColor"/>; the modal adds its card over it.
    /// </summary>
    public static Control CreateModalOverlay(Control host, string name, int zIndex, Color scrimColor)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return UiChromeBuilders.CreateModalOverlay(host, name, zIndex, scrimColor);
    }

    /// <summary>Makes <paramref name="overlay"/>, a node that is already the modal, a full-screen overlay: it stops the mouse and carries a scrim of <paramref name="scrimColor"/>.</summary>
    public static void ConfigureModalOverlay(Control overlay, Color scrimColor)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        UiChromeBuilders.ConfigureModalOverlay(overlay, scrimColor);
    }

    public static Color ForItemRarity(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Common => AstralPalette.TextSecondary,
        ItemRarity.Rare => AstralPalette.PlayerAccent,
        ItemRarity.Mythic => AstralPalette.AccentBrass,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not an item rarity.")
    };

    public static Color ForCardRarity(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => AstralPalette.TextDim,
        CardRarity.Common => AstralPalette.TextSecondary,
        CardRarity.Rare => AstralPalette.PlayerAccent,
        CardRarity.Heroic => AstralPalette.AccentBrass,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a card rarity.")
    };

    public static Color ForCosmeticRarity(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Uncommon => AstralPalette.PlayerAccent,
        CosmeticRarity.Rare => AstralPalette.EclipseViolet,
        CosmeticRarity.Mythic => AstralPalette.TierApexGold,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a cosmetic rarity.")
    };

    public static Color ParseHexSafe(string? hex, Color fallback) =>
        !string.IsNullOrWhiteSpace(hex) && Color.HtmlIsValid(hex) ? Color.FromHtml(hex) : fallback;

    public static IReadOnlyList<HeroCosmeticDefinition> ResolveEquippedCosmeticList(
        HeroCosmeticsSnapshot cosmetics,
        CommanderDefId commanderId,
        IContentCatalog catalog) =>
        [.. cosmetics.EquippedFor(commanderId).Values.Select(catalog.GetCosmetic)];

    public static PanelContainer BuildCosmeticDropShowcase(
        HeroCosmeticDefinition cosmetic,
        bool isEquipped,
        string headerLabel,
        Action onToggleEquip) =>
        UiCosmeticShowcase.Build(cosmetic, isEquipped, headerLabel, onToggleEquip);
}
