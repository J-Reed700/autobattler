using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The body of the forge's panel: the strip of the three operations' tabs, over the inset workspace whose pages they
/// switch between.
/// </summary>
internal sealed class ForgeCampFrame
{
    /// <summary>Builds the body into the panel's <paramref name="shellCol"/>, adding each tab's button to <paramref name="tabs"/>.</summary>
    public ForgeCampFrame(VBoxContainer shellCol, SegmentedTabs<ForgeTab> tabs)
    {
        ArgumentNullException.ThrowIfNull(shellCol);
        ArgumentNullException.ThrowIfNull(tabs);

        // Body Container
        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 24);
        bodyMargin.AddThemeConstantOverride("margin_right", 24);
        bodyMargin.AddThemeConstantOverride("margin_top", 16);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 20);
        shellCol.AddChild(bodyMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        bodyMargin.AddChild(rootCol);

        RestTab = AddTabs(rootCol, tabs);
        Workspace = AddWorkspace(rootCol);
    }

    /// <summary>The rest's tab button, whose tooltip says what the rest repairs.</summary>
    public Button RestTab { get; }

    /// <summary>The stack the tabs' pages are built into, one over another.</summary>
    public Control Workspace { get; }

    // Sleek 3-Segment Horizontal Tab Bar
    private static Button AddTabs(VBoxContainer rootCol, SegmentedTabs<ForgeTab> tabs)
    {
        var tabRow = new HBoxContainer();
        tabRow.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(tabRow);

        Button restTab = AddTab(tabRow, tabs, ForgeTab.Rest, "REPAIR HULL", tooltip: string.Empty);
        AddTab(tabRow, tabs, ForgeTab.Upgrade, "UPGRADE SCHEMATIC", "Upgrade one unupgraded schematic");
        AddTab(tabRow, tabs, ForgeTab.Enchant, "ENCHANT CHASSIS", "Bind a Forge Enchantment to a Unit/Banner");
        return restTab;
    }

    private static Button AddTab(HBoxContainer tabRow, SegmentedTabs<ForgeTab> tabs, ForgeTab tab, string text, string tooltip)
    {
        Button button = TabButton.Create(text, tooltip, 42f);
        tabs.AddButton(tab, button);
        tabRow.AddChild(button);
        return button;
    }

    // Workspace inset container
    private static Control AddWorkspace(VBoxContainer rootCol)
    {
        var workspacePanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        workspacePanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        rootCol.AddChild(workspacePanel);

        var wsMargin = new MarginContainer();
        wsMargin.AddThemeConstantOverride("margin_left", 22);
        wsMargin.AddThemeConstantOverride("margin_right", 22);
        wsMargin.AddThemeConstantOverride("margin_top", 20);
        wsMargin.AddThemeConstantOverride("margin_bottom", 20);
        workspacePanel.AddChild(wsMargin);

        var wsStack = new Control
        {
            CustomMinimumSize = new Vector2(0f, 340f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        wsMargin.AddChild(wsStack);
        return wsStack;
    }
}
