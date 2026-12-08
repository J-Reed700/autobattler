using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The deck viewer's frame: the scrim over the screen behind it, and the drawer, whose column holds the header, the
/// navigation, the armed module's bar and the open tab's page, top to bottom.
/// </summary>
internal static class DeckViewerFrame
{
    /// <summary>Builds the frame into <paramref name="overlay"/>, and returns the drawer's column, still empty.</summary>
    public static VBoxContainer Build(Control overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        AstralUiKit.ConfigureModalOverlay(overlay);

        var outerMargin = new MarginContainer();
        outerMargin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        outerMargin.AddThemeConstantOverride("margin_left", 24);
        outerMargin.AddThemeConstantOverride("margin_right", 24);
        outerMargin.AddThemeConstantOverride("margin_top", 12);
        outerMargin.AddThemeConstantOverride("margin_bottom", 12);
        overlay.AddChild(outerMargin);

        return AddColumn(AddDrawer(outerMargin));
    }

    /// <summary>Adds the horizontal body row and scrolling host of the open tab's page to the foot of <paramref name="column"/>.</summary>
    public static (HBoxContainer BodyRow, VBoxContainer PageHost) AddPageHost(VBoxContainer column)
    {
        ArgumentNullException.ThrowIfNull(column);
        var bodyRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        bodyRow.AddThemeConstantOverride("separation", 16);
        column.AddChild(bodyRow);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        bodyRow.AddChild(scroll);

        var pageHost = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        pageHost.AddThemeConstantOverride("separation", 16);
        scroll.AddChild(pageHost);
        return (bodyRow, pageHost);
    }

    private static VBoxContainer AddDrawer(MarginContainer outerMargin)
    {
        var modalPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        modalPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                DeckViewerPalette.DrawerFill,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 20));
        outerMargin.AddChild(modalPanel);

        var drawerShell = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        drawerShell.AddThemeConstantOverride("separation", 0);
        modalPanel.AddChild(drawerShell);

        // Crisp 2px top brushed brass architectural bar
        drawerShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));
        return drawerShell;
    }

    private static VBoxContainer AddColumn(VBoxContainer drawerShell)
    {
        var innerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        innerMargin.AddThemeConstantOverride("margin_left", 28);
        innerMargin.AddThemeConstantOverride("margin_right", 28);
        innerMargin.AddThemeConstantOverride("margin_top", 20);
        innerMargin.AddThemeConstantOverride("margin_bottom", 20);
        drawerShell.AddChild(innerMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        innerMargin.AddChild(rootCol);
        return rootCol;
    }
}
