using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Builds matte carbon tactical panel, card, tray, and micro-tag style boxes.</summary>
internal static class UiPanelStyles
{
    private const int MaxPanelCornerRadius = 6;
    private const int MaxCompactCornerRadius = 4;
    private const int MaxBorderWidth = 2;
    private const int MaxShadowSize = 18;

    public static StyleBoxFlat MakeTacticalPanel(
        Color? bg = null,
        Color? border = null,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10)
    {
        ValidateRange(cornerRadius, 0, MaxPanelCornerRadius, nameof(cornerRadius));
        return new StyleBoxSpec(
            bg ?? AstralPalette.PanelBg,
            border ?? AstralPalette.Hairline,
            cornerRadius,
            borderWidth,
            shadowSize,
            AstralPalette.ShadowAmbient,
            new Vector2(0.0f, 3.0f)).Build();
    }

    public static StyleBoxFlat MakeAccentCardStyle(
        bool selected = false,
        Color? bg = null,
        int cornerRadius = 3)
    {
        ValidateRange(cornerRadius, 0, MaxPanelCornerRadius, nameof(cornerRadius));
        Color resolvedBg = bg ?? (selected ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceBase);
        Color resolvedBorder = selected ? AstralPalette.AccentBrass : AstralPalette.Hairline;

        var spec = new StyleBoxSpec(
            resolvedBg,
            resolvedBorder,
            cornerRadius,
            BorderWidth: 1,
            ShadowSize: selected ? 16 : 10,
            ShadowColor: selected ? AstralPalette.ShadowStrong : AstralPalette.ShadowAmbient,
            ShadowOffset: new Vector2(0.0f, selected ? 4.0f : 3.0f))
        {
            BorderTop = selected ? 2 : 1
        };
        return spec.Build();
    }

    public static StyleBoxFlat MakeInsetTrayStyle(Color? border = null, int cornerRadius = 2)
    {
        ValidateRange(cornerRadius, 0, MaxCompactCornerRadius, nameof(cornerRadius));
        return new StyleBoxSpec(
            AstralPalette.SurfaceInset,
            border ?? AstralPalette.Hairline,
            cornerRadius).Build();
    }

    public static StyleBoxFlat MakeGlassCardStyle(
        Color bg,
        Color border,
        int cornerRadius = 3,
        int borderWidth = 1,
        int shadowSize = 10,
        Color? shadowColor = null)
    {
        ValidateRange(cornerRadius, 0, MaxPanelCornerRadius, nameof(cornerRadius));
        ValidateRange(borderWidth, 0, MaxBorderWidth, nameof(borderWidth));
        ValidateRange(shadowSize, 0, MaxShadowSize, nameof(shadowSize));

        Color disciplinedBorder = DisciplineBorderColor(border);
        Color resolvedShadow = shadowSize > 0
            ? (shadowColor ?? AstralPalette.ShadowAmbient)
            : Colors.Transparent;

        return new StyleBoxSpec(
            bg,
            disciplinedBorder,
            cornerRadius,
            borderWidth,
            shadowSize,
            resolvedShadow,
            new Vector2(0.0f, shadowSize > 0 ? 3.0f : 0.0f)).Build();
    }

    public static StyleBoxFlat MakePillStyle(Color accent, float bgAlpha = 0.22f, int cornerRadius = 2)
    {
        ValidateRange(cornerRadius, 0, MaxCompactCornerRadius, nameof(cornerRadius));
        Color bg = AstralPalette.Blend(
            AstralPalette.SurfaceInset,
            accent,
            0.08f,
            Math.Clamp(0.86f + bgAlpha * 0.10f, 0.80f, 0.96f));
        Color border = AstralPalette.Blend(AstralPalette.Hairline, accent, 0.35f, 0.85f);

        var spec = new StyleBoxSpec(bg, border, cornerRadius) { BorderLeft = 2 };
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

        return AstralPalette.Blend(AstralPalette.HairlineStrong, border, 0.65f, border.A);
    }

    private static void ValidateRange(int value, int min, int max, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, min, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, max, paramName);
    }
}
