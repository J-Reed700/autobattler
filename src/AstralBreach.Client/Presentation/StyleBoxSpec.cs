using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Describes a flat architectural panel or chrome style box without exceeding 7 constructor parameters.</summary>
internal sealed record StyleBoxSpec(
    Color Bg,
    Color Border,
    int CornerRadius = 3,
    int BorderWidth = 1,
    int ShadowSize = 0,
    Color? ShadowColor = null,
    Vector2? ShadowOffset = null)
{
    public int BorderLeft { get; init; } = BorderWidth;
    public int BorderTop { get; init; } = BorderWidth;

    public StyleBoxFlat Build() => new()
    {
        BgColor = Bg,
        BorderColor = Border,
        CornerRadiusTopLeft = CornerRadius,
        CornerRadiusTopRight = CornerRadius,
        CornerRadiusBottomLeft = CornerRadius,
        CornerRadiusBottomRight = CornerRadius,
        CornerDetail = 4,
        BorderWidthLeft = BorderLeft,
        BorderWidthRight = BorderWidth,
        BorderWidthTop = BorderTop,
        BorderWidthBottom = BorderWidth,
        ShadowColor = ShadowColor ?? Colors.Transparent,
        ShadowSize = ShadowSize,
        ShadowOffset = ShadowOffset ?? Vector2.Zero,
        AntiAliasing = true,
        AntiAliasingSize = 1.0f
    };
}
