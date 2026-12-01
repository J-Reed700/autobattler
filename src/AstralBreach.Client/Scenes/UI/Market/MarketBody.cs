using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market's scrolling body under its header, where the offers and the Chassis Purge are laid out.</summary>
internal static class MarketBody
{
    /// <summary>Adds the body to the panel's <paramref name="shellCol"/> and returns the column its sections go in.</summary>
    public static VBoxContainer Create(VBoxContainer shellCol)
    {
        ArgumentNullException.ThrowIfNull(shellCol);

        // Body Container
        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 24);
        bodyMargin.AddThemeConstantOverride("margin_right", 24);
        bodyMargin.AddThemeConstantOverride("margin_top", 18);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 20);
        shellCol.AddChild(bodyMargin);

        var bodyScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        bodyMargin.AddChild(bodyScroll);

        var bodyCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        bodyCol.AddThemeConstantOverride("separation", 18);
        bodyScroll.AddChild(bodyCol);
        return bodyCol;
    }
}
