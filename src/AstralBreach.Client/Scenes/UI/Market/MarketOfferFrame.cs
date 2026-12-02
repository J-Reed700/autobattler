using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>An offer's tile: a raised panel under an accent strip, greyed once the offer is sold.</summary>
internal static class MarketOfferFrame
{
    /// <summary>Builds a tile of at least <paramref name="minSize"/>, and returns it with the column its content goes in.</summary>
    public static (PanelContainer Panel, VBoxContainer Content) Create(Color accent, bool sold, Vector2 minSize)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = minSize,
            Modulate = sold ? VoidMarketPalette.SoldTint : Colors.White
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var stack = new VBoxContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        stack.AddThemeConstantOverride("separation", 0);
        panel.AddChild(stack);

        stack.AddChild(AstralUiKit.CreateAccentStrip(sold ? AstralPalette.Hairline : accent, 2f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        stack.AddChild(margin);

        var contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 7);
        margin.AddChild(contentCol);

        return (panel, contentCol);
    }
}
