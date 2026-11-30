using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Monolith Tactical ("Astral Breach") design system and widget builders.
/// Enforces disciplined 90/8/2 color hierarchy, crisp 1px structural hairlines,
/// sharp architectural geometry (2-4px radii), and studio typography (Chakra Petch, Barlow, IBM Plex Mono).
/// </summary>
public static class AstralUiKit
{
    private const string GlassSheenShaderPath = "res://Shaders/ui_glass_sheen.gdshader";

    private static readonly Color HeaderBg = new(0.052f, 0.060f, 0.078f, 0.97f);
    private static readonly Color BackdropScrimTint = new(0.025f, 0.030f, 0.042f, 1.0f);
    private static readonly Color AmbientShadow = new(0.0f, 0.0f, 0.0f, 0.56f);

    /// <summary>
    /// Builds the root Godot <see cref="Theme"/> applying Barlow/Chakra/Mono typography,
    /// sleek dark scrollbars, hairline separators, and matte tooltip styling globally.
    /// </summary>
    public static Theme BuildGlobalTheme()
    {
        var theme = new Theme();

        Font? bodyFont = ArtRegistry.BodyFont;
        Font? bodySemi = ArtRegistry.BodySemiBoldFont;
        Font? displayFont = ArtRegistry.DisplayFont;

        if (bodyFont is not null)
        {
            theme.DefaultFont = bodyFont;
            theme.SetFont("font", "Label", bodyFont);
            theme.SetFont("font", "LineEdit", bodyFont);
            theme.SetFont("normal_font", "RichTextLabel", bodyFont);
            theme.SetFont("italics_font", "RichTextLabel", bodyFont);
            theme.SetFont("font", "TooltipLabel", bodyFont);
        }

        if (bodySemi is not null)
        {
            theme.SetFont("bold_font", "RichTextLabel", bodySemi);
            theme.SetFont("bold_italics_font", "RichTextLabel", bodySemi);
        }

        if (displayFont is not null)
        {
            theme.SetFont("font", "Button", displayFont);
        }

        theme.DefaultFontSize = 13;

        theme.SetColor("font_color", "Label", AstralPalette.TextPrimary);
        theme.SetColor("default_color", "RichTextLabel", AstralPalette.TextPrimary);
        theme.SetColor("font_color", "TooltipLabel", AstralPalette.TextPrimary);
        theme.SetFontSize("font_size", "TooltipLabel", 12);

        // Tooltip panel
        StyleBoxFlat tooltipStyle = MakeTacticalPanel(
            AstralPalette.SurfaceBase,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 12);
        tooltipStyle.ContentMarginLeft = 10.0f;
        tooltipStyle.ContentMarginRight = 10.0f;
        tooltipStyle.ContentMarginTop = 6.0f;
        tooltipStyle.ContentMarginBottom = 6.0f;
        theme.SetStylebox("panel", "TooltipPanel", tooltipStyle);

        // Sleek minimal scrollbars
        var scrollTrack = new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.06f, 0.08f, 0.55f),
            CornerRadiusTopLeft = 2,
            CornerRadiusTopRight = 2,
            CornerRadiusBottomLeft = 2,
            CornerRadiusBottomRight = 2,
            ContentMarginLeft = 3,
            ContentMarginRight = 3,
            ContentMarginTop = 3,
            ContentMarginBottom = 3
        };
        var scrollGrabber = new StyleBoxFlat
        {
            BgColor = new Color(0.24f, 0.28f, 0.36f, 0.85f),
            CornerRadiusTopLeft = 2,
            CornerRadiusTopRight = 2,
            CornerRadiusBottomLeft = 2,
            CornerRadiusBottomRight = 2
        };
        var scrollGrabberHover = new StyleBoxFlat
        {
            BgColor = new Color(0.38f, 0.44f, 0.54f, 0.95f),
            CornerRadiusTopLeft = 2,
            CornerRadiusTopRight = 2,
            CornerRadiusBottomLeft = 2,
            CornerRadiusBottomRight = 2
        };
        foreach (string barType in new[] { "VScrollBar", "HScrollBar" })
        {
            theme.SetStylebox("scroll", barType, scrollTrack);
            theme.SetStylebox("grabber", barType, scrollGrabber);
            theme.SetStylebox("grabber_highlight", barType, scrollGrabberHover);
            theme.SetStylebox("grabber_pressed", barType, scrollGrabberHover);
        }

        // Hairline Separators
        var hSep = new StyleBoxLine
        {
            Color = AstralPalette.Hairline,
            Thickness = 1
        };
        var vSep = new StyleBoxLine
        {
            Color = AstralPalette.Hairline,
            Thickness = 1,
            Vertical = true
        };
        theme.SetStylebox("separator", "HSeparator", hSep);
        theme.SetStylebox("separator", "VSeparator", vSep);

        return theme;
    }

    // ── Typography Helpers ──────────────────────────────────────────────────

    public static void StyleDisplayLabel(
        Label label,
        int fontSize,
        Color? color = null,
        bool bold = false,
        int letterSpacing = 1)
    {
        Font? baseFont = bold ? ArtRegistry.DisplayBoldFont : ArtRegistry.DisplayFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);

        if (baseFont is not null)
        {
            label.AddThemeFontOverride("font", letterSpacing != 0
                ? new FontVariation { BaseFont = baseFont, SpacingGlyph = letterSpacing }
                : baseFont);
        }
    }

    public static void StyleMonoLabel(
        Label label,
        int fontSize,
        Color? color = null,
        bool bold = false,
        int letterSpacing = 0)
    {
        Font? baseFont = bold ? ArtRegistry.MonoBoldFont : ArtRegistry.MonoFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);

        if (baseFont is not null)
        {
            label.AddThemeFontOverride("font", letterSpacing != 0
                ? new FontVariation { BaseFont = baseFont, SpacingGlyph = letterSpacing }
                : baseFont);
        }
    }

    public static void StyleBodyLabel(
        Label label,
        int fontSize,
        Color? color = null,
        bool semiBold = false)
    {
        Font? baseFont = semiBold ? ArtRegistry.BodySemiBoldFont : ArtRegistry.BodyFont;
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? AstralPalette.TextPrimary);

        if (baseFont is not null)
        {
            label.AddThemeFontOverride("font", baseFont);
        }
    }

    public static void StyleEyebrowLabel(Label label, Color? color = null, int fontSize = 10)
    {
        label.Text = (label.Text ?? string.Empty).Trim().ToUpperInvariant();
        StyleMonoLabel(label, fontSize, color ?? AstralPalette.TextDim, bold: true, letterSpacing: 2);
    }

    // ── Architectural Surface Builders ──────────────────────────────────────

    /// <summary>
    /// Creates a crisp matte carbon tactical panel style with hairline border and pure dark elevation shadow.
    /// </summary>
    public static StyleBoxFlat MakeTacticalPanel(
        Color? bg = null,
        Color? border = null,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10)
    {
        return BuildStyleBox(
            bg ?? AstralPalette.PanelBg,
            border ?? AstralPalette.Hairline,
            Math.Clamp(cornerRadius, 0, 6),
            borderWidth,
            borderWidth,
            borderWidth,
            borderWidth,
            shadowSize,
            AmbientShadow,
            new Vector2(0.0f, 3.0f));
    }

    /// <summary>
    /// Creates a matte tactical card with neutral 1px side/bottom hairlines and a refined 2px top accent bar
    /// (or full crisp brass frame when selected). Signature Destiny 2 / Arknights architectural look.
    /// </summary>
    public static StyleBoxFlat MakeAccentCardStyle(
        Color accent,
        bool selected = false,
        Color? bg = null,
        int cornerRadius = 3)
    {
        Color resolvedBg = bg ?? (selected ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceBase);
        Color resolvedBorder = selected ? AstralPalette.AccentBrass : AstralPalette.Hairline;

        if (!selected)
        {
            // Keep sides & bottom crisp neutral; callers can add a top/left ColorRect hairline strip if desired.
            return BuildStyleBox(
                resolvedBg,
                resolvedBorder,
                Math.Clamp(cornerRadius, 0, 6),
                borderLeft: 1,
                borderRight: 1,
                borderTop: 1,
                borderBottom: 1,
                shadowSize: 10,
                shadowColor: AmbientShadow,
                shadowOffset: new Vector2(0.0f, 3.0f));
        }

        return BuildStyleBox(
            resolvedBg,
            resolvedBorder,
            Math.Clamp(cornerRadius, 0, 6),
            borderLeft: 1,
            borderRight: 1,
            borderTop: 2,
            borderBottom: 1,
            shadowSize: 16,
            shadowColor: new Color(0.0f, 0.0f, 0.0f, 0.68f),
            shadowOffset: new Vector2(0.0f, 4.0f));
    }

    /// <summary>
    /// Creates a recessed dark tray style for inset sections, relic wells, and inputs.
    /// </summary>
    public static StyleBoxFlat MakeInsetTrayStyle(Color? border = null, int cornerRadius = 2)
    {
        return BuildStyleBox(
            AstralPalette.SurfaceInset,
            border ?? AstralPalette.Hairline,
            Math.Clamp(cornerRadius, 0, 4),
            1,
            1,
            1,
            1,
            shadowSize: 0,
            shadowColor: Colors.Transparent,
            shadowOffset: Vector2.Zero);
    }

    /// <summary>
    /// Backward-compatible matte architectural surface builder.
    /// Enforces tight geometry (max 4px corners), restrained 1-2px borders, and pure dark shadows (no neon halos).
    /// </summary>
    public static StyleBoxFlat MakeGlassCardStyle(
        Color bg,
        Color border,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10,
        Color? shadowColor = null)
    {
        // Desaturate overly bright borders automatically so legacy call sites stay disciplined.
        Color disciplinedBorder = DisciplineBorderColor(border);
        int crispRadius = Math.Clamp(cornerRadius, 0, 4);
        int crispBorder = Math.Clamp(borderWidth, 0, 2);
        int crispShadow = Math.Clamp(shadowSize, 0, 18);

        // Never allow colored neon drop shadows; keep elevation purely dark ambient occlusion.
        Color resolvedShadow = shadowColor.HasValue && shadowColor.Value.A <= 0.01f
            ? Colors.Transparent
            : new Color(0.0f, 0.0f, 0.0f, crispShadow > 0 ? 0.56f : 0.0f);

        return BuildStyleBox(
            bg,
            disciplinedBorder,
            crispRadius,
            crispBorder,
            crispBorder,
            crispBorder,
            crispBorder,
            crispShadow,
            resolvedShadow,
            new Vector2(0.0f, crispShadow > 0 ? 3.0f : 0.0f));
    }

    /// <summary>
    /// Creates a sleek matte obsidian top command header bar with a crisp hairline bottom rule
    /// and restrained top edge accent.
    /// </summary>
    public static StyleBoxFlat MakeElevatedHeaderStyle(Color accent, int cornerRadius = 2)
    {
        int crispRadius = Math.Clamp(cornerRadius, 0, 4);
        StyleBoxFlat style = BuildStyleBox(
            HeaderBg,
            AstralPalette.Hairline,
            crispRadius,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: 10,
            shadowColor: new Color(0.0f, 0.0f, 0.0f, 0.50f),
            shadowOffset: new Vector2(0.0f, 2.0f));

        style.ContentMarginLeft = 16.0f;
        style.ContentMarginRight = 16.0f;
        style.ContentMarginTop = 10.0f;
        style.ContentMarginBottom = 10.0f;
        return style;
    }

    /// <summary>
    /// Creates a sharp architectural micro-tag style (2px corners, dark carbon fill, subtle border — zero candy pills).
    /// </summary>
    public static StyleBoxFlat MakePillStyle(Color accent, float bgAlpha = 0.22f, int cornerRadius = 2)
    {
        // Always clamp radius to sharp micro-tag geometry rather than bubbly 999px capsules.
        int tagRadius = cornerRadius > 6 ? 2 : Math.Clamp(cornerRadius, 0, 4);
        var bg = new Color(
            Mathf.Lerp(AstralPalette.SurfaceInset.R, accent.R, 0.08f),
            Mathf.Lerp(AstralPalette.SurfaceInset.G, accent.G, 0.08f),
            Mathf.Lerp(AstralPalette.SurfaceInset.B, accent.B, 0.08f),
            Math.Clamp(0.86f + bgAlpha * 0.10f, 0.80f, 0.96f));
        var border = new Color(
            Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.35f),
            Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.35f),
            Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.35f),
            0.85f);

        return BuildStyleBox(
            bg,
            border,
            tagRadius,
            borderLeft: 2,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: 0,
            shadowColor: Colors.Transparent,
            shadowOffset: Vector2.Zero);
    }

    /// <summary>
    /// Builds a crisp architectural micro-tag badge with IBM Plex Mono uppercase typography.
    /// </summary>
    public static PanelContainer CreateBadge(string text, Color accent, int fontSize = 10, string? tooltip = null)
    {
        bool hasTooltip = !string.IsNullOrWhiteSpace(tooltip);
        var panel = new PanelContainer
        {
            MouseFilter = hasTooltip ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            TooltipText = hasTooltip ? tooltip! : string.Empty
        };
        panel.AddThemeStyleboxOverride("panel", MakePillStyle(accent));

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 7);
        margin.AddThemeConstantOverride("margin_right", 7);
        margin.AddThemeConstantOverride("margin_top", 2);
        margin.AddThemeConstantOverride("margin_bottom", 2);
        panel.AddChild(margin);

        var label = new Label
        {
            Text = (text ?? string.Empty).ToUpperInvariant(),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        Color mutedText = accent.Lerp(AstralPalette.TextPrimary, 0.45f);
        StyleMonoLabel(label, fontSize, mutedText, bold: true, letterSpacing: 1);
        margin.AddChild(label);

        return panel;
    }

    /// <summary>
    /// Creates a crisp 1px horizontal or vertical accent bar for architectural card headers/edges.
    /// </summary>
    public static ColorRect CreateAccentStrip(Color color, float thickness = 2.0f, bool vertical = false)
    {
        return new ColorRect
        {
            Color = color,
            CustomMinimumSize = vertical ? new Vector2(thickness, 0.0f) : new Vector2(0.0f, thickness),
            SizeFlagsHorizontal = vertical ? Control.SizeFlags.ShrinkBegin : Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = vertical ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkBegin,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
    }

    /// <summary>
    /// Creates a clean 1px vertical hairline divider for horizontal telemetry bars.
    /// </summary>
    public static ColorRect CreateVerticalRule(float height = 24.0f, Color? color = null)
    {
        return new ColorRect
        {
            Color = color ?? AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(1.0f, height),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
    }

    /// <summary>
    /// Builds a stacked micro-label + tabular mono value cell for AAA command HUD bars.
    /// </summary>
    public static VBoxContainer CreateTelemetryCell(
        string eyebrow,
        string initialValue,
        out Label valueLabel,
        Color? valueColor = null,
        int valueFontSize = 14)
    {
        var col = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        col.AddThemeConstantOverride("separation", 1);

        var topLbl = new Label
        {
            Text = (eyebrow ?? string.Empty).ToUpperInvariant(),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleMonoLabel(topLbl, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        col.AddChild(topLbl);

        valueLabel = new Label
        {
            Text = initialValue ?? string.Empty,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleMonoLabel(valueLabel, valueFontSize, valueColor ?? AstralPalette.TextPrimary, bold: true);
        col.AddChild(valueLabel);

        return col;
    }

    // ── Disciplined Button Hierarchy ────────────────────────────────────────

    /// <summary>
    /// Primary CTA button: solid brushed brass fill with high-contrast dark carbon display text.
    /// Reserve for the single most important action on screen.
    /// </summary>
    public static Button CreatePrimaryButton(string text, float minHeight = 44.0f, int fontSize = 14) =>
        CreateActionButton(text, AstralPalette.AccentBrass, minHeight, fontSize, primary: true);

    /// <summary>
    /// Secondary button: matte dark graphite surface with crisp 1px neutral hairline border and off-white text.
    /// </summary>
    public static Button CreateSecondaryButton(string text, float minHeight = 38.0f, int fontSize = 13) =>
        CreateActionButton(text, AstralPalette.HairlineStrong, minHeight, fontSize, primary: false);

    /// <summary>
    /// Ghost / utility button: low-profile dark translucent chrome for tertiary actions (Randomize, Mute, Menu).
    /// </summary>
    public static Button CreateGhostButton(string text, float minHeight = 34.0f, int fontSize = 12)
    {
        var btn = new Button
        {
            Text = text ?? string.Empty,
            CustomMinimumSize = new Vector2(0.0f, minHeight),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };

        StyleBoxFlat normal = BuildStyleBox(
            new Color(0.07f, 0.085f, 0.11f, 0.45f),
            new Color(AstralPalette.Hairline.R, AstralPalette.Hairline.G, AstralPalette.Hairline.B, 0.72f),
            2, 1, 1, 1, 1, 0, Colors.Transparent, Vector2.Zero);

        StyleBoxFlat hover = BuildStyleBox(
            AstralPalette.SurfaceHover,
            AstralPalette.HairlineStrong,
            2, 1, 1, 1, 1, 0, Colors.Transparent, Vector2.Zero);

        StyleBoxFlat pressed = BuildStyleBox(
            AstralPalette.SurfaceInset,
            AstralPalette.HairlineStrong,
            2, 1, 1, 1, 1, 0, Colors.Transparent, Vector2.Zero);

        StyleBoxFlat disabled = BuildStyleBox(
            new Color(0.04f, 0.05f, 0.07f, 0.35f),
            new Color(AstralPalette.Hairline.R, AstralPalette.Hairline.G, AstralPalette.Hairline.B, 0.30f),
            2, 1, 1, 1, 1, 0, Colors.Transparent, Vector2.Zero);

        ApplyButtonPadding(normal);
        ApplyButtonPadding(hover);
        ApplyButtonPadding(pressed);
        ApplyButtonPadding(disabled);

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover", hover);
        btn.AddThemeStyleboxOverride("pressed", pressed);
        btn.AddThemeStyleboxOverride("disabled", disabled);

        ApplyButtonTypography(btn, fontSize, mono: true);
        btn.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrassBright);
        btn.AddThemeColorOverride("font_disabled_color", new Color(0.38f, 0.42f, 0.48f, 0.55f));
        return btn;
    }

    /// <summary>
    /// Applies clean segmented-tab / toggle styling (active = crisp elevated slate with top brass indicator;
    /// inactive = quiet recessed dark carbon).
    /// </summary>
    public static void ApplySegmentedState(Button btn, bool active, Color? activeAccent = null)
    {
        Color accent = activeAccent ?? AstralPalette.AccentBrass;

        StyleBoxFlat normal = active
            ? BuildStyleBox(
                AstralPalette.SurfaceElevated,
                accent,
                cornerRadius: 2,
                borderLeft: 1,
                borderRight: 1,
                borderTop: 2,
                borderBottom: 1,
                shadowSize: 0,
                shadowColor: Colors.Transparent,
                shadowOffset: Vector2.Zero)
            : BuildStyleBox(
                AstralPalette.SurfaceInset,
                AstralPalette.Hairline,
                cornerRadius: 2,
                borderLeft: 1,
                borderRight: 1,
                borderTop: 1,
                borderBottom: 1,
                shadowSize: 0,
                shadowColor: Colors.Transparent,
                shadowOffset: Vector2.Zero);

        StyleBoxFlat hover = active
            ? BuildStyleBox(
                AstralPalette.SurfaceHover,
                accent.Lightened(0.12f),
                cornerRadius: 2,
                borderLeft: 1,
                borderRight: 1,
                borderTop: 2,
                borderBottom: 1,
                shadowSize: 0,
                shadowColor: Colors.Transparent,
                shadowOffset: Vector2.Zero)
            : BuildStyleBox(
                AstralPalette.PanelBg,
                AstralPalette.HairlineStrong,
                cornerRadius: 2,
                borderLeft: 1,
                borderRight: 1,
                borderTop: 1,
                borderBottom: 1,
                shadowSize: 0,
                shadowColor: Colors.Transparent,
                shadowOffset: Vector2.Zero);

        StyleBoxFlat pressed = BuildStyleBox(
            AstralPalette.SurfaceInset,
            accent,
            cornerRadius: 2,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 2,
            borderBottom: 1,
            shadowSize: 0,
            shadowColor: Colors.Transparent,
            shadowOffset: Vector2.Zero);

        ApplyButtonPadding(normal);
        ApplyButtonPadding(hover);
        ApplyButtonPadding(pressed);

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover", hover);
        btn.AddThemeStyleboxOverride("pressed", pressed);

        btn.AddThemeColorOverride("font_color", active ? AstralPalette.TextPrimary : AstralPalette.TextMuted);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", accent);
    }

    /// <summary>
    /// Builds a styled action <see cref="Button"/> following strict Primary vs Secondary studio hierarchy.
    /// Primary buttons use solid brushed brass/semantic fill with crisp dark typography;
    /// Secondary buttons use restrained matte graphite with subtle neutral hairlines (no neon outlines).
    /// </summary>
    public static Button CreateActionButton(
        string text,
        Color accent,
        float minHeight = 40.0f,
        int fontSize = 13,
        bool primary = false)
    {
        var btn = new Button
        {
            Text = text ?? string.Empty,
            CustomMinimumSize = new Vector2(0.0f, minHeight),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };

        // Determine if this primary button is a danger/crimson action vs standard brushed brass CTA.
        bool isDanger = primary && accent.R > 0.65f && accent.G < 0.45f && accent.B < 0.48f;
        Color primaryFill = isDanger ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass;
        Color primaryHover = isDanger ? AstralPalette.EnemyAccent.Lightened(0.10f) : AstralPalette.AccentBrassBright;
        Color primaryPressed = isDanger ? AstralPalette.EnemyAccent.Darkened(0.12f) : AstralPalette.AccentBrass.Darkened(0.12f);

        Color normalBg = primary ? primaryFill : AstralPalette.PanelBg;
        Color hoverBg = primary ? primaryHover : AstralPalette.SurfaceHover;
        Color pressedBg = primary ? primaryPressed : AstralPalette.SurfaceInset;
        Color disabledBg = new(0.055f, 0.064f, 0.082f, 0.72f);

        Color normalBorder = primary
            ? primaryHover
            : AstralPalette.HairlineStrong;
        Color hoverBorder = primary
            ? primaryHover.Lightened(0.15f)
            : AstralPalette.TextDim;
        Color disabledBorder = new(0.14f, 0.16f, 0.20f, 0.55f);

        StyleBoxFlat normalStyle = BuildStyleBox(
            normalBg,
            normalBorder,
            cornerRadius: 3,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: primary ? 8 : 0,
            shadowColor: primary ? new Color(0.0f, 0.0f, 0.0f, 0.45f) : Colors.Transparent,
            shadowOffset: primary ? new Vector2(0.0f, 2.0f) : Vector2.Zero);

        StyleBoxFlat hoverStyle = BuildStyleBox(
            hoverBg,
            hoverBorder,
            cornerRadius: 3,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: primary ? 10 : 4,
            shadowColor: new Color(0.0f, 0.0f, 0.0f, 0.48f),
            shadowOffset: new Vector2(0.0f, 2.0f));

        StyleBoxFlat pressedStyle = BuildStyleBox(
            pressedBg,
            primary ? primaryFill : AstralPalette.AccentBrass,
            cornerRadius: 3,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: 0,
            shadowColor: Colors.Transparent,
            shadowOffset: Vector2.Zero);

        StyleBoxFlat disabledStyle = BuildStyleBox(
            disabledBg,
            disabledBorder,
            cornerRadius: 3,
            borderLeft: 1,
            borderRight: 1,
            borderTop: 1,
            borderBottom: 1,
            shadowSize: 0,
            shadowColor: Colors.Transparent,
            shadowOffset: Vector2.Zero);

        ApplyButtonPadding(normalStyle);
        ApplyButtonPadding(hoverStyle);
        ApplyButtonPadding(pressedStyle);
        ApplyButtonPadding(disabledStyle);

        btn.AddThemeStyleboxOverride("normal", normalStyle);
        btn.AddThemeStyleboxOverride("hover", hoverStyle);
        btn.AddThemeStyleboxOverride("pressed", pressedStyle);
        btn.AddThemeStyleboxOverride("disabled", disabledStyle);

        ApplyButtonTypography(btn, fontSize, mono: false, bold: primary);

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

        return btn;
    }

    /// <summary>
    /// Builds a crisp 1px architectural horizontal rule (zero glowing fantasy filigree).
    /// </summary>
    public static HBoxContainer CreateFiligreeDivider(Color accent, float alpha = 0.45f)
    {
        float clampedAlpha = Math.Clamp(alpha, 0.15f, 0.85f);
        Color ruleColor = new(
            Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.25f),
            Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.25f),
            Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.25f),
            clampedAlpha);

        var row = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center
        };
        row.AddThemeConstantOverride("separation", 6);

        var leftRule = new ColorRect
        {
            Color = ruleColor,
            CustomMinimumSize = new Vector2(16.0f, 1.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        row.AddChild(leftRule);

        var centerNotch = new ColorRect
        {
            Color = new Color(accent.R, accent.G, accent.B, Math.Clamp(clampedAlpha + 0.15f, 0.25f, 0.75f)),
            CustomMinimumSize = new Vector2(20.0f, 2.0f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        row.AddChild(centerNotch);

        var rightRule = new ColorRect
        {
            Color = ruleColor,
            CustomMinimumSize = new Vector2(16.0f, 1.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        row.AddChild(rightRule);

        return row;
    }

    /// <summary>
    /// Builds a two-line studio section header with uppercase tracked IBM Plex Mono eyebrow
    /// and crisp Chakra Petch title.
    /// </summary>
    public static VBoxContainer CreateSectionHeader(string eyebrow, string title, Color accent)
    {
        var col = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        col.AddThemeConstantOverride("separation", 2);

        var eyebrowLabel = new Label
        {
            Text = (eyebrow ?? string.Empty).Trim().ToUpperInvariant(),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        Color mutedAccent = accent.Lerp(AstralPalette.TextSecondary, 0.35f);
        StyleMonoLabel(eyebrowLabel, 10, mutedAccent, bold: true, letterSpacing: 2);
        col.AddChild(eyebrowLabel);

        var titleLabel = new Label
        {
            Text = title ?? string.Empty,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleDisplayLabel(titleLabel, 20, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        col.AddChild(titleLabel);

        return col;
    }

    /// <summary>
    /// Builds a full-rect layered backdrop with strong desaturated atmospheric scrim
    /// so illustrated environments add mood without competing with foreground UI legibility.
    /// </summary>
    public static Control CreateBackdropLayer(string backdropKey, Color fallbackColor, float scrimAlpha = 0.74f)
    {
        // Enforce minimum dark scrim so busy illustrations never overpower foreground typography.
        float clampedScrim = Math.Clamp(Math.Max(scrimAlpha, 0.68f), 0.68f, 0.94f);

        var root = new Control
        {
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var fallback = new ColorRect
        {
            Color = fallbackColor,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        fallback.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(fallback);

        Texture2D? texture = ArtRegistry.GetBackdrop(backdropKey ?? string.Empty);
        var artwork = new TextureRect
        {
            Texture = texture,
            Visible = texture is not null,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            Modulate = new Color(0.62f, 0.66f, 0.72f, 1.0f), // Desaturate backdrop luminance subtly
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        artwork.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(artwork);

        var scrim = new ColorRect
        {
            Color = new Color(BackdropScrimTint.R, BackdropScrimTint.G, BackdropScrimTint.B, clampedScrim),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(scrim);

        var vignetteGradient = new Gradient();
        vignetteGradient.SetColor(0, new Color(BackdropScrimTint.R, BackdropScrimTint.G, BackdropScrimTint.B, 0.0f));
        vignetteGradient.SetColor(1, new Color(0.015f, 0.018f, 0.026f, 0.72f));

        var vignetteTex = new GradientTexture2D
        {
            Width = 256,
            Height = 256,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.42f),
            FillTo = new Vector2(1.0f, 1.0f),
            Gradient = vignetteGradient
        };

        var vignette = new TextureRect
        {
            Texture = vignetteTex,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        vignette.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(vignette);

        return root;
    }

    /// <summary>
    /// Creates an ultra-subtle static architectural matte surface finish (1px top catch + grounding falloff).
    /// Zero animated rainbow foil sweep.
    /// </summary>
    public static ColorRect CreateSheenOverlay(Color accent, float strength = 0.06f)
    {
        float clampedStrength = Math.Clamp(strength, 0.0f, 0.12f);
        var overlay = new ColorRect
        {
            Color = Colors.White,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        Shader? shader = ArtRegistry.LoadShaderSafe(GlassSheenShaderPath);
        if (shader is not null)
        {
            var mat = new ShaderMaterial { Shader = shader };
            mat.SetShaderParameter("tint_color", new Color(0.08f, 0.10f, 0.14f, 0.02f));
            mat.SetShaderParameter("sheen_color", accent.Lerp(Colors.White, 0.70f));
            mat.SetShaderParameter("sheen_strength", clampedStrength);
            mat.SetShaderParameter("sheen_speed", 0.0f);
            mat.SetShaderParameter("corner_vignette", 0.22f);
            overlay.Material = mat;
        }
        else
        {
            overlay.Color = new Color(0.92f, 0.94f, 0.98f, 0.02f);
        }

        return overlay;
    }

    /// <summary>
    /// Returns the restrained semantic accent for an <see cref="ItemRarity"/>.
    /// </summary>
    public static Color ForItemRarity(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Common => AstralPalette.TextSecondary,
        ItemRarity.Rare => AstralPalette.PlayerAccent,
        ItemRarity.Mythic => AstralPalette.AccentBrass,
        _ => AstralPalette.HairlineStrong
    };

    /// <summary>
    /// Returns the restrained semantic accent for a <see cref="CardRarity"/>.
    /// </summary>
    public static Color ForCardRarity(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => AstralPalette.TextDim,
        CardRarity.Common => AstralPalette.TextSecondary,
        CardRarity.Rare => AstralPalette.PlayerAccent,
        CardRarity.Heroic => AstralPalette.AccentBrass,
        _ => AstralPalette.HairlineStrong
    };

    private static Color DisciplineBorderColor(Color border)
    {
        // If a caller passes pure brass or neutral graphite, keep it crisp;
        // otherwise blend slightly toward neutral hairline so panels never scream neon.
        float maxC = MathF.Max(border.R, MathF.Max(border.G, border.B));
        float minC = MathF.Min(border.R, MathF.Min(border.G, border.B));
        float sat = maxC > 0.001f ? (maxC - minC) / maxC : 0.0f;

        if (sat <= 0.35f)
        {
            return border;
        }

        return new Color(
            Mathf.Lerp(AstralPalette.HairlineStrong.R, border.R, 0.65f),
            Mathf.Lerp(AstralPalette.HairlineStrong.G, border.G, 0.65f),
            Mathf.Lerp(AstralPalette.HairlineStrong.B, border.B, 0.65f),
            border.A);
    }

    private static void ApplyButtonTypography(Button btn, int fontSize, bool mono, bool bold = false)
    {
        Font? font = mono
            ? (bold ? ArtRegistry.MonoBoldFont : ArtRegistry.MonoFont)
            : (bold ? ArtRegistry.DisplayBoldFont : ArtRegistry.DisplayFont);

        btn.AddThemeFontSizeOverride("font_size", fontSize);
        if (font is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation
            {
                BaseFont = font,
                SpacingGlyph = 1
            });
        }
    }

    private static StyleBoxFlat BuildStyleBox(
        Color bg,
        Color border,
        int cornerRadius,
        int borderLeft,
        int borderRight,
        int borderTop,
        int borderBottom,
        int shadowSize,
        Color shadowColor,
        Vector2 shadowOffset)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            CornerRadiusTopLeft = cornerRadius,
            CornerRadiusTopRight = cornerRadius,
            CornerRadiusBottomLeft = cornerRadius,
            CornerRadiusBottomRight = cornerRadius,
            CornerDetail = 4,
            BorderWidthLeft = borderLeft,
            BorderWidthRight = borderRight,
            BorderWidthTop = borderTop,
            BorderWidthBottom = borderBottom,
            ShadowColor = shadowColor,
            ShadowSize = shadowSize,
            ShadowOffset = shadowOffset,
            AntiAliasing = true,
            AntiAliasingSize = 1.0f
        };
    }

    private static void ApplyButtonPadding(StyleBoxFlat style)
    {
        style.ContentMarginLeft = 14.0f;
        style.ContentMarginRight = 14.0f;
        style.ContentMarginTop = 6.0f;
        style.ContentMarginBottom = 6.0f;
    }

    public static Color ForCosmeticRarity(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Mythic => AstralPalette.TierApexGold,
        CosmeticRarity.Rare => AstralPalette.EclipseViolet,
        _ => AstralPalette.PlayerAccent
    };

    public static Color ParseHexSafe(string? hex, Color fallback)
    {
        if (!string.IsNullOrWhiteSpace(hex) && Color.HtmlIsValid(hex))
        {
            return Color.FromHtml(hex);
        }

        return fallback;
    }

    public static IReadOnlyList<HeroCosmeticDefinition> ResolveEquippedCosmeticList(
        MetaProfile? profile,
        CommanderDefId commanderId,
        IContentCatalog? catalog)
    {
        if (profile is null || catalog is null)
        {
            return [];
        }

        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = profile.GetEquippedCosmetics(commanderId);
        if (equipped.Count == 0)
        {
            return [];
        }

        var result = new List<HeroCosmeticDefinition>(equipped.Count);
        foreach ((_, CosmeticDefId cosId) in equipped)
        {
            if (catalog.Cosmetics.TryGetValue(cosId, out HeroCosmeticDefinition? def))
            {
                result.Add(def);
            }
        }

        return result;
    }

    public static PanelContainer BuildCosmeticDropShowcase(
        HeroCosmeticDefinition cosmetic,
        bool isEquipped,
        string headerLabel,
        Action onToggleEquip)
    {
        Color rarityColor = ForCosmeticRarity(cosmetic.Rarity);
        Color primarySwatch = ParseHexSafe(cosmetic.PrimaryColorHex, rarityColor);

        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isEquipped ? AstralPalette.AccentBrass : rarityColor,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 12));

        var shell = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);

        shell.AddChild(CreateAccentStrip(primarySwatch, 3.0f, vertical: true));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);

        var swatchChip = new PanelContainer
        {
            CustomMinimumSize = new Vector2(44f, 44f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        swatchChip.AddThemeStyleboxOverride(
            "panel",
            BuildStyleBox(
                primarySwatch.Darkened(0.65f),
                primarySwatch,
                cornerRadius: 2,
                borderLeft: 2,
                borderRight: 2,
                borderTop: 2,
                borderBottom: 2,
                shadowSize: 8,
                shadowColor: new Color(primarySwatch.R, primarySwatch.G, primarySwatch.B, 0.35f),
                shadowOffset: Vector2.Zero));
        row.AddChild(swatchChip);

        var slotLbl = new Label
        {
            Text = cosmetic.Slot.ToString().ToUpperInvariant()[..2],
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        StyleMonoLabel(slotLbl, 12, primarySwatch, bold: true, letterSpacing: 1);
        swatchChip.AddChild(slotLbl);

        var infoCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        infoCol.AddThemeConstantOverride("separation", 3);
        row.AddChild(infoCol);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        infoCol.AddChild(hdrRow);

        var hdrLbl = new Label { Text = $"{headerLabel}  ·  {cosmetic.Slot.ToString().ToUpperInvariant()} SLOT  ·  {cosmetic.Rarity.ToString().ToUpperInvariant()}" };
        StyleMonoLabel(hdrLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        hdrRow.AddChild(hdrLbl);

        var nameLbl = new Label { Text = cosmetic.Name };
        StyleDisplayLabel(nameLbl, 15, AstralPalette.TextPrimary, bold: true);
        infoCol.AddChild(nameLbl);

        var descLbl = new Label
        {
            Text = cosmetic.Description,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        StyleBodyLabel(descLbl, 12, AstralPalette.TextSecondary);
        infoCol.AddChild(descLbl);

        Button equipBtn = isEquipped
            ? CreateSecondaryButton("EQUIPPED ✓", minHeight: 36f, fontSize: 11)
            : CreatePrimaryButton("EQUIP ON HERO", minHeight: 36f, fontSize: 11);
        equipBtn.CustomMinimumSize = new Vector2(144f, 36f);
        equipBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        equipBtn.Pressed += onToggleEquip;
        row.AddChild(equipBtn);

        return panel;
    }
}
