using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds architectural chrome widgets: badges, dividers, rules, telemetry cells, headers, and backdrops.</summary>
internal static class UiChromeBuilders
{
    public static PanelContainer CreateBadge(string text, Color accent, int fontSize = 10, string? tooltip = null)
    {
        bool hasTooltip = !string.IsNullOrWhiteSpace(tooltip);
        var panel = new PanelContainer
        {
            MouseFilter = hasTooltip ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            TooltipText = hasTooltip ? tooltip! : string.Empty
        };
        panel.AddThemeStyleboxOverride("panel", UiPanelStyles.MakePillStyle(accent));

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
        AstralUiKit.StyleMonoLabel(label, fontSize, mutedText, bold: true, letterSpacing: 1);
        margin.AddChild(label);

        return panel;
    }

    public static ColorRect CreateAccentStrip(Color color, float thickness = 2.0f, bool vertical = false) => new()
    {
        Color = color,
        CustomMinimumSize = vertical ? new Vector2(thickness, 0.0f) : new Vector2(0.0f, thickness),
        SizeFlagsHorizontal = vertical ? Control.SizeFlags.ShrinkBegin : Control.SizeFlags.ExpandFill,
        SizeFlagsVertical = vertical ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkBegin,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

    public static ColorRect CreateVerticalRule(float height = 24.0f, Color? color = null) => new()
    {
        Color = color ?? AstralPalette.Hairline,
        CustomMinimumSize = new Vector2(1.0f, height),
        SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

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
        AstralUiKit.StyleMonoLabel(topLbl, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        col.AddChild(topLbl);

        valueLabel = new Label
        {
            Text = initialValue ?? string.Empty,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(valueLabel, valueFontSize, valueColor ?? AstralPalette.TextPrimary, bold: true);
        col.AddChild(valueLabel);

        return col;
    }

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

        row.AddChild(CreateRuleSegment(ruleColor, new Vector2(16.0f, 1.0f), expand: true));
        row.AddChild(CreateRuleSegment(
            new Color(accent.R, accent.G, accent.B, Math.Clamp(clampedAlpha + 0.15f, 0.25f, 0.75f)),
            new Vector2(20.0f, 2.0f),
            expand: false));
        row.AddChild(CreateRuleSegment(ruleColor, new Vector2(16.0f, 1.0f), expand: true));
        return row;
    }

    public static VBoxContainer CreateSectionHeader(string eyebrow, string title, Color accent)
    {
        var col = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        col.AddThemeConstantOverride("separation", 2);

        var eyebrowLabel = new Label
        {
            Text = (eyebrow ?? string.Empty).Trim().ToUpperInvariant(),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        Color mutedAccent = accent.Lerp(AstralPalette.TextSecondary, 0.35f);
        AstralUiKit.StyleMonoLabel(eyebrowLabel, 10, mutedAccent, bold: true, letterSpacing: 2);
        col.AddChild(eyebrowLabel);

        var titleLabel = new Label { Text = title ?? string.Empty, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(titleLabel, 20, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        col.AddChild(titleLabel);

        return col;
    }

    public static Control CreateBackdropLayer(ArtLibrary art, string backdropKey, Color fallbackColor, float scrimAlpha = 0.54f)
    {
        var root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var fallback = new ColorRect { Color = fallbackColor, MouseFilter = Control.MouseFilterEnum.Ignore };
        fallback.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(fallback);

        root.AddChild(ProceduralBackdropLibrary.CreateBackdropNode(art, backdropKey, scrimAlpha));
        return root;
    }

    public static Control CreateModalOverlay(Control host, string name, int zIndex, Color scrimColor)
    {
        var overlay = new Control { Name = name, Visible = false, ZIndex = zIndex };
        ConfigureModalOverlay(overlay, scrimColor);
        host.AddChild(overlay);
        return overlay;
    }

    public static void ConfigureModalOverlay(Control overlay, Color scrimColor)
    {
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        overlay.MouseFilter = Control.MouseFilterEnum.Stop;

        var scrim = new ColorRect { Color = scrimColor, MouseFilter = Control.MouseFilterEnum.Stop };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        overlay.AddChild(scrim);
    }

    private static ColorRect CreateRuleSegment(Color color, Vector2 size, bool expand)
    {
        var rect = new ColorRect
        {
            Color = color,
            CustomMinimumSize = size,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        if (expand)
        {
            rect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        }

        return rect;
    }
}
