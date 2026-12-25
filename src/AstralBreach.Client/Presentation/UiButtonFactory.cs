using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds Primary, Danger, Tinted Primary, Secondary, Ghost, and Segmented toggle buttons in the tactical studio style.</summary>
internal static class UiButtonFactory
{
    public static Button CreateGhostButton(string text, float minHeight = 34.0f, int fontSize = 12)
    {
        Button btn = CreateBaseButton(text, minHeight);
        ApplyStateStyles(
            btn,
            normal: FlatBox(AstralPalette.GhostButtonBg, AstralPalette.WithAlpha(AstralPalette.Hairline, 0.72f)),
            hover: FlatBox(AstralPalette.SurfaceHover, AstralPalette.HairlineStrong),
            pressed: FlatBox(AstralPalette.SurfaceInset, AstralPalette.HairlineStrong),
            disabled: FlatBox(AstralPalette.GhostButtonDisabledBg, AstralPalette.WithAlpha(AstralPalette.Hairline, 0.30f)));

        ApplyButtonTypography(btn, fontSize, mono: true);
        btn.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrassBright);
        btn.AddThemeColorOverride("font_disabled_color", AstralPalette.GhostButtonDisabledText);
        return btn;
    }

    public static void ApplySegmentedState(Button btn, bool active, Color? activeAccent = null)
    {
        Color accent = activeAccent ?? AstralPalette.AccentBrass;
        ApplyStateStyles(
            btn,
            normal: FlatBox(active ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceInset, active ? accent : AstralPalette.Hairline, topBorder: active ? 2 : 1),
            hover: FlatBox(active ? AstralPalette.SurfaceHover : AstralPalette.PanelBg, active ? accent.Lightened(0.12f) : AstralPalette.HairlineStrong, topBorder: active ? 2 : 1),
            pressed: FlatBox(AstralPalette.SurfaceInset, accent, topBorder: 2));

        btn.AddThemeColorOverride("font_color", active ? AstralPalette.TextPrimary : AstralPalette.TextMuted);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", accent);
    }

    public static Button CreatePrimaryButton(string text, float minHeight = 44.0f, int fontSize = 14) =>
        CreateFilledButton(
            text,
            AstralPalette.AccentBrass,
            AstralPalette.AccentBrassBright,
            AstralPalette.AccentBrass.Darkened(0.12f),
            AstralPalette.TextOnBrass,
            AstralPalette.TextOnBrass,
            new Vector2(minHeight, fontSize));

    public static Button CreateDangerButton(string text, float minHeight = 40.0f, int fontSize = 13) =>
        CreateFilledButton(
            text,
            AstralPalette.EnemyAccent,
            AstralPalette.EnemyAccent.Lightened(0.10f),
            AstralPalette.EnemyAccent.Darkened(0.12f),
            AstralPalette.TextPrimary,
            Colors.White,
            new Vector2(minHeight, fontSize));

    public static Button CreateTintedPrimaryButton(string text, Color fill, float minHeight = 40.0f, int fontSize = 13) =>
        CreateFilledButton(
            text,
            fill,
            fill.Lightened(0.10f),
            fill.Darkened(0.12f),
            AstralPalette.TextPrimary,
            Colors.White,
            new Vector2(minHeight, fontSize));

    public static Button CreateSecondaryButton(string text, float minHeight = 38.0f, int fontSize = 13)
    {
        Button btn = CreateBaseButton(text, minHeight);
        ApplyStateStyles(
            btn,
            normal: ActionBox(AstralPalette.PanelBg, AstralPalette.HairlineStrong, 0, Colors.Transparent),
            hover: ActionBox(AstralPalette.SurfaceHover, AstralPalette.TextDim, 4, AstralPalette.ShadowHover),
            pressed: ActionBox(AstralPalette.SurfaceInset, AstralPalette.AccentBrass, 0, Colors.Transparent),
            disabled: DisabledActionBox());
        ApplyButtonTypography(btn, fontSize, mono: false, bold: false);
        ApplyFontColors(btn, AstralPalette.TextPrimary, Colors.White, AstralPalette.AccentBrassBright);
        return btn;
    }

    private static Button CreateFilledButton(
        string text,
        Color fill,
        Color hover,
        Color pressed,
        Color textNormal,
        Color textHover,
        Vector2 sizeAndFont)
    {
        Button btn = CreateBaseButton(text, sizeAndFont.X);
        ApplyStateStyles(
            btn,
            normal: ActionBox(fill, hover, 8, AstralPalette.ShadowSoft),
            hover: ActionBox(hover, hover.Lightened(0.15f), 10, AstralPalette.ShadowHover),
            pressed: ActionBox(pressed, fill, 0, Colors.Transparent),
            disabled: DisabledActionBox());
        ApplyButtonTypography(btn, (int)sizeAndFont.Y, mono: false, bold: true);
        ApplyFontColors(btn, textNormal, textHover, textNormal);
        return btn;
    }

    private static void ApplyFontColors(Button btn, Color normal, Color hover, Color pressed)
    {
        btn.AddThemeColorOverride("font_color", normal);
        btn.AddThemeColorOverride("font_hover_color", hover);
        btn.AddThemeColorOverride("font_pressed_color", pressed);
        btn.AddThemeColorOverride("font_disabled_color", AstralPalette.ActionDisabledText);
    }

    private static StyleBoxFlat DisabledActionBox() =>
        ActionBox(AstralPalette.ActionDisabledBg, AstralPalette.ActionDisabledBorder, 0, Colors.Transparent);

    private static Button CreateBaseButton(string? text, float minHeight) => new()
    {
        Text = text ?? string.Empty,
        CustomMinimumSize = new Vector2(0.0f, minHeight),
        FocusMode = Control.FocusModeEnum.None,
        MouseDefaultCursorShape = Control.CursorShape.PointingHand
    };

    private static StyleBoxFlat FlatBox(Color bg, Color border, int cornerRadius = 2, int topBorder = 1) =>
        new StyleBoxSpec(bg, border, cornerRadius) { BorderTop = topBorder }.Build();

    private static StyleBoxFlat ActionBox(Color bg, Color border, int shadowSize, Color shadowColor) =>
        new StyleBoxSpec(
            bg,
            border,
            CornerRadius: 3,
            BorderWidth: 1,
            ShadowSize: shadowSize,
            ShadowColor: shadowColor,
            ShadowOffset: shadowSize > 0 ? new Vector2(0.0f, 2.0f) : Vector2.Zero).Build();

    private static void ApplyStateStyles(
        Button btn,
        StyleBoxFlat normal,
        StyleBoxFlat hover,
        StyleBoxFlat pressed,
        StyleBoxFlat? disabled = null)
    {
        ApplyPaddedStyle(btn, "normal", normal);
        ApplyPaddedStyle(btn, "hover", hover);
        ApplyPaddedStyle(btn, "pressed", pressed);
        if (disabled is not null)
        {
            ApplyPaddedStyle(btn, "disabled", disabled);
        }
    }

    private static void ApplyPaddedStyle(Button btn, string state, StyleBoxFlat style)
    {
        style.ContentMarginLeft = 14.0f;
        style.ContentMarginRight = 14.0f;
        style.ContentMarginTop = 6.0f;
        style.ContentMarginBottom = 6.0f;
        btn.AddThemeStyleboxOverride(state, style);
    }

    private static void ApplyButtonTypography(Button btn, int fontSize, bool mono, bool bold = false)
    {
        Font font = mono
            ? (bold ? ClientFonts.MonoBoldFont : ClientFonts.MonoFont)
            : (bold ? ClientFonts.DisplayBoldFont : ClientFonts.DisplayFont);

        btn.AddThemeFontSizeOverride("font_size", fontSize);
        btn.AddThemeFontOverride("font", new FontVariation { BaseFont = font, SpacingGlyph = 1 });
    }
}
