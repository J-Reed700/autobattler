using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// The armory's dossier under its top bar: a panel under a brass strip holding the relay's title, the three tabs, and
/// the workspace their pages share. It sits below the run's top bar, centered at a set minimum width, with a heading of
/// its own where <see cref="HeaderedScreenPanel"/> has a header bar, so it doesn't use that panel.
/// </summary>
internal static class ArmoryDossier
{
    /// <summary>Adds the dossier to <paramref name="outerCol"/> and returns the workspace the tabs' pages go in.</summary>
    public static Control Create(VBoxContainer outerCol, SegmentedTabs<ArmoryTab> tabs)
    {
        ArgumentNullException.ThrowIfNull(outerCol);
        ArgumentNullException.ThrowIfNull(tabs);
        VBoxContainer rootCol = AddShell(AddPanel(outerCol));
        AddHeading(rootCol);
        AddTabRow(rootCol, tabs);
        return AddWorkspace(rootCol);
    }

    private static PanelContainer AddPanel(VBoxContainer outerCol)
    {
        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 32);
        bodyMargin.AddThemeConstantOverride("margin_right", 32);
        bodyMargin.AddThemeConstantOverride("margin_top", 20);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 24);
        outerCol.AddChild(bodyMargin);

        var dossierPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(1040f, 0f),
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        dossierPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(ArmoryRelayPalette.DossierFill, AstralPalette.HairlineStrong, 3, 1, 18));
        bodyMargin.AddChild(dossierPanel);
        return dossierPanel;
    }

    private static VBoxContainer AddShell(PanelContainer dossierPanel)
    {
        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        dossierPanel.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var innerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        innerMargin.AddThemeConstantOverride("margin_left", 26);
        innerMargin.AddThemeConstantOverride("margin_right", 26);
        innerMargin.AddThemeConstantOverride("margin_top", 20);
        innerMargin.AddThemeConstantOverride("margin_bottom", 22);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        innerMargin.AddChild(rootCol);
        return rootCol;
    }

    private static void AddHeading(VBoxContainer rootCol)
    {
        var headerCol = new VBoxContainer();
        headerCol.AddThemeConstantOverride("separation", 4);
        rootCol.AddChild(headerCol);

        var eyebrowLbl = new Label { Text = "TACTICAL LOGISTICS STATION" };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.AccentBrass, 10);
        headerCol.AddChild(eyebrowLbl);

        var titleLbl = new Label
        {
            Text = "ARMORY RELAY",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        headerCol.AddChild(titleLbl);

        var subtitleLbl = new Label
        {
            Text = "Select ONE logistics operation: Draft Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card in your Deck.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 13, AstralPalette.TextSecondary);
        headerCol.AddChild(subtitleLbl);
    }

    private static void AddTabRow(VBoxContainer rootCol, SegmentedTabs<ArmoryTab> tabs)
    {
        var tabRow = new HBoxContainer();
        tabRow.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(tabRow);

        Button gearTabBtn = TabButton.Create("DRAFT GEAR", "Draft 1 Cybernetic Gear module into your Armory Stash", 40f);
        tabs.AddButton(ArmoryTab.DraftGear, gearTabBtn);
        tabRow.AddChild(gearTabBtn);

        Button cardTabBtn = TabButton.Create("REQUISITION CARD", "Draft 1 high-tier tactical schematic into your Deck", 40f);
        tabs.AddButton(ArmoryTab.RequisitionCard, cardTabBtn);
        tabRow.AddChild(cardTabBtn);

        Button replicateTabBtn = TabButton.Create("REPLICATE CARD", "Duplicate an existing schematic from your Deck", 40f);
        tabs.AddButton(ArmoryTab.ReplicateCard, replicateTabBtn);
        tabRow.AddChild(replicateTabBtn);
    }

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
        wsMargin.AddThemeConstantOverride("margin_left", 18);
        wsMargin.AddThemeConstantOverride("margin_right", 18);
        wsMargin.AddThemeConstantOverride("margin_top", 16);
        wsMargin.AddThemeConstantOverride("margin_bottom", 16);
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
