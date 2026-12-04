using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds Primary, Secondary, Ghost, and Segmented toggle buttons in the tactical studio style.</summary>
internal static class UiButtonFactory
{
    public static Button CreateGhostButton(string text, float minHeight = 34.0f, int fontSize = 12)
    {
        Button btn = CreateBaseButton(text, minHeight);
        ApplyStateStyles(
            btn,
            normal: FlatBox(new Color(0.07f, 0.085f, 0.11f, 0.45f), new Color(AstralPalette.Hairline.R, AstralPalette.Hairline.G, AstralPalette.Hairline.B, 0.72f)),
            hover: FlatBox(AstralPalette.SurfaceHover, AstralPalette.HairlineStrong),
            pressed: FlatBox(AstralPalette.SurfaceInset, AstralPalette.HairlineStrong),
            disabled: FlatBox(new Color(0.04f, 0.05f, 0.07f, 0.35f), new Color(AstralPalette.Hairline.R, AstralPalette.Hairline.G, AstralPalette.Hairline.B, 0.30f)));

        ApplyButtonTypography(btn, fontSize, mono: true);
        btn.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrassBright);
        btn.AddThemeColorOverride("font_disabled_color", new Color(0.38f, 0.42f, 0.48f, 0.55f));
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

    public static Button CreateActionButton(
        string text,
        Color accent,
        float minHeight = 40.0f,
        int fontSize = 13,
        bool primary = false)
    {
        Button btn = CreateBaseButton(text, minHeight);
        bool isDanger = primary && accent.R > 0.65f && accent.G < 0.45f && accent.B < 0.48f;
        ApplyActionStyles(btn, primary, isDanger);
        ApplyButtonTypography(btn, fontSize, mono: false, bold: primary);
        ApplyActionColors(btn, primary, isDanger);
        return btn;
    }

    private static Button CreateBaseButton(string? text, float minHeight) => new()
    {
        Text = text ?? string.Empty,
        CustomMinimumSize = new Vector2(0.0f, minHeight),
        FocusMode = Control.FocusModeEnum.None,
        MouseDefaultCursorShape = Control.CursorShape.PointingHand
    };

    private static void ApplyActionStyles(Button btn, bool primary, bool isDanger)
    {
        Color primaryFill = isDanger ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass;
        Color primaryHover = isDanger ? AstralPalette.EnemyAccent.Lightened(0.10f) : AstralPalette.AccentBrassBright;
        Color primaryPressed = isDanger ? AstralPalette.EnemyAccent.Darkened(0.12f) : AstralPalette.AccentBrass.Darkened(0.12f);

        Color normalBorder = primary ? primaryHover : AstralPalette.HairlineStrong;
        Color hoverBorder = primary ? primaryHover.Lightened(0.15f) : AstralPalette.TextDim;

        ApplyStateStyles(
            btn,
            normal: ActionBox(primary ? primaryFill : AstralPalette.PanelBg, normalBorder, primary ? 8 : 0, primary ? new Color(0.0f, 0.0f, 0.0f, 0.45f) : Colors.Transparent),
            hover: ActionBox(primary ? primaryHover : AstralPalette.SurfaceHover, hoverBorder, primary ? 10 : 4, new Color(0.0f, 0.0f, 0.0f, 0.48f)),
            pressed: ActionBox(primary ? primaryPressed : AstralPalette.SurfaceInset, primary ? primaryFill : AstralPalette.AccentBrass, 0, Colors.Transparent),
            disabled: ActionBox(new Color(0.055f, 0.064f, 0.082f, 0.72f), new Color(0.14f, 0.16f, 0.20f, 0.55f), 0, Colors.Transparent));
    }

    private static void ApplyActionColors(Button btn, bool primary, bool isDanger)
    {
        Color textNormal = primary
            ? (isDanger ? AstralPalette.TextPrimary : AstralPalette.TextOnBrass)
            : AstralPalette.TextPrimary;
        Color textHover = primary
            ? (isDanger ? Colors.White : AstralPalette.TextOnBrass)
            : Colors.White;
        Color textPressed = primary
            ? (isDanger ? AstralPalette.TextPrimary : AstralPalette.TextOnBrass)
            : AstralPalette.AccentBrassBright;

        btn.AddThemeColorOverride("font_color", textNormal);
        btn.AddThemeColorOverride("font_hover_color", textHover);
        btn.AddThemeColorOverride("font_pressed_color", textPressed);
        btn.AddThemeColorOverride("font_disabled_color", new Color(0.42f, 0.46f, 0.54f, 0.65f));
    }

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
