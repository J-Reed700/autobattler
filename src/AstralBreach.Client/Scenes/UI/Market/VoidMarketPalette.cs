using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market's own colors.</summary>
internal static class VoidMarketPalette
{
    /// <summary>The market's panel: the base surface, letting a little of the market's backdrop through.</summary>
    public static readonly Color PanelFill = new(AstralPalette.SurfaceBase, 0.88f);

    /// <summary>The tint over a sold offer's tile, greying and fading it.</summary>
    public static readonly Color SoldTint = new(0.68f, 0.70f, 0.76f, 0.65f);
}
