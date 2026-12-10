using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The body of the forge's panel: the strip of the four operations' tabs, over the inset workspace whose pages they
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
        bodyMargin.AddThemeConstantOverride("margin_left", 20);
        bodyMargin.AddThemeConstantOverride("margin_right", 20);
        bodyMargin.AddThemeConstantOverride("margin_top", 12);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 16);
        shellCol.AddChild(bodyMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 12);
        bodyMargin.AddChild(rootCol);

        (RestTab, AscendTab) = AddTabs(rootCol, tabs);
        Workspace = AddWorkspace(rootCol);
    }

    /// <summary>The rest's tab button, whose tooltip says what the rest repairs.</summary>
    public Button RestTab { get; }

    /// <summary>The ascend tab's button, whose tooltip says how many tributes the forge offers.</summary>
    public Button AscendTab { get; }

    /// <summary>The stack the tabs' pages are built into, one over another.</summary>
    public Control Workspace { get; }

    // Sleek 4-Segment Horizontal Tab Bar
    private static (Button RestTab, Button AscendTab) AddTabs(VBoxContainer rootCol, SegmentedTabs<ForgeTab> tabs)
    {
        var tabRow = new HBoxContainer();
        tabRow.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(tabRow);

        Button restTab = AddTab(tabRow, tabs, ForgeTab.Rest, "REPAIR HULL", tooltip: string.Empty);
        AddTab(tabRow, tabs, ForgeTab.Upgrade, "UPGRADE SCHEMATIC", "Upgrade one unupgraded schematic");
        AddTab(tabRow, tabs, ForgeTab.Enchant, "ENCHANT CHASSIS", "Bind a Foundry Enchantment to a Unit/Banner");
        Button ascendTab = AddTab(tabRow, tabs, ForgeTab.Ascend, ForgeAscensionText.AscendTabLabel, tooltip: string.Empty);
        return (restTab, ascendTab);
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

        var wsMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        wsMargin.AddThemeConstantOverride("margin_left", 16);
        wsMargin.AddThemeConstantOverride("margin_right", 16);
        wsMargin.AddThemeConstantOverride("margin_top", 14);
        wsMargin.AddThemeConstantOverride("margin_bottom", 14);
        workspacePanel.AddChild(wsMargin);

        var wsStack = new Control
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        wsMargin.AddChild(wsStack);
        return wsStack;
    }
}
