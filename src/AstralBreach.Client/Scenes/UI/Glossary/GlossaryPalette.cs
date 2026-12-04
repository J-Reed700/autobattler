using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Glossary;

/// <summary>Shared layout dimensions and colors for <see cref="GlossaryStackOverlay"/>.</summary>
internal static class GlossaryPalette
{
    public const float CardWidth = 440.0f;
    public const float MaxCardHeight = 460.0f;
    public const int MaxVisibleCards = 4;

    public static readonly Color ScrimColor = new(0.012f, 0.015f, 0.022f, 0.78f);
    public static readonly Color CardBgColor = AstralPalette.SurfaceBase;
    public static readonly Color BreadcrumbBarBg = AstralPalette.SurfaceInset;
    public static readonly Color ChipBgColor = AstralPalette.PanelBg;
}
