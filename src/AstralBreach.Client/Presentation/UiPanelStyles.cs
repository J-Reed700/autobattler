using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds matte carbon tactical panel, card, tray, header, and micro-tag style boxes.</summary>
internal static class UiPanelStyles
{
    private static readonly Color HeaderBg = new(0.052f, 0.060f, 0.078f, 0.97f);
    private static readonly Color AmbientShadow = new(0.0f, 0.0f, 0.0f, 0.56f);

    public static StyleBoxFlat MakeTacticalPanel(
        Color? bg = null,
        Color? border = null,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10) =>
        new StyleBoxSpec(
            bg ?? AstralPalette.PanelBg,
            border ?? AstralPalette.Hairline,
            Math.Clamp(cornerRadius, 0, 6),
            borderWidth,
            shadowSize,
            AmbientShadow,
            new Vector2(0.0f, 3.0f)).Build();

    public static StyleBoxFlat MakeAccentCardStyle(
        Color accent,
        bool selected = false,
        Color? bg = null,
        int cornerRadius = 3)
    {
        _ = accent;
        Color resolvedBg = bg ?? (selected ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceBase);
        Color resolvedBorder = selected ? AstralPalette.AccentBrass : AstralPalette.Hairline;
        int clampedRadius = Math.Clamp(cornerRadius, 0, 6);

        var spec = new StyleBoxSpec(
            resolvedBg,
            resolvedBorder,
            clampedRadius,
            BorderWidth: 1,
            ShadowSize: selected ? 16 : 10,
            ShadowColor: selected ? new Color(0.0f, 0.0f, 0.0f, 0.68f) : AmbientShadow,
            ShadowOffset: new Vector2(0.0f, selected ? 4.0f : 3.0f))
        {
            BorderTop = selected ? 2 : 1
        };
        return spec.Build();
    }

    public static StyleBoxFlat MakeInsetTrayStyle(Color? border = null, int cornerRadius = 2) =>
        new StyleBoxSpec(
            AstralPalette.SurfaceInset,
            border ?? AstralPalette.Hairline,
            Math.Clamp(cornerRadius, 0, 4)).Build();

    public static StyleBoxFlat MakeGlassCardStyle(
        Color bg,
        Color border,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10,
        Color? shadowColor = null)
    {
        Color disciplinedBorder = DisciplineBorderColor(border);
        int crispRadius = Math.Clamp(cornerRadius, 0, 4);
        int crispBorder = Math.Clamp(borderWidth, 0, 2);
        int crispShadow = Math.Clamp(shadowSize, 0, 18);

        Color resolvedShadow = shadowColor.HasValue && shadowColor.Value.A <= 0.01f
            ? Colors.Transparent
            : new Color(0.0f, 0.0f, 0.0f, crispShadow > 0 ? 0.56f : 0.0f);

        return new StyleBoxSpec(
            bg,
            disciplinedBorder,
            crispRadius,
            crispBorder,
            crispShadow,
            resolvedShadow,
            new Vector2(0.0f, crispShadow > 0 ? 3.0f : 0.0f)).Build();
    }

    public static StyleBoxFlat MakeElevatedHeaderStyle(Color accent, int cornerRadius = 2)
    {
        _ = accent;
        StyleBoxFlat style = new StyleBoxSpec(
            HeaderBg,
            AstralPalette.Hairline,
            Math.Clamp(cornerRadius, 0, 4),
            BorderWidth: 1,
            ShadowSize: 10,
            ShadowColor: new Color(0.0f, 0.0f, 0.0f, 0.50f),
            ShadowOffset: new Vector2(0.0f, 2.0f)).Build();

        style.ContentMarginLeft = 16.0f;
        style.ContentMarginRight = 16.0f;
        style.ContentMarginTop = 10.0f;
        style.ContentMarginBottom = 10.0f;
        return style;
    }

    public static StyleBoxFlat MakePillStyle(Color accent, float bgAlpha = 0.22f, int cornerRadius = 2)
    {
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

        var spec = new StyleBoxSpec(bg, border, tagRadius) { BorderLeft = 2 };
        return spec.Build();
    }

    private static Color DisciplineBorderColor(Color border)
    {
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
}
