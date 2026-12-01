using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>The frame each armory tab's page shares: its heading, and the line shown in place of its offers when it has none.</summary>
internal static class ArmoryTabPage
{
    /// <summary>Adds <paramref name="tab"/>'s page to the workspace, with its empty line hidden, and returns both.</summary>
    public static (VBoxContainer Page, Label Empty) Create(
        Control workspace,
        SegmentedTabs<ArmoryTab> tabs,
        ArmoryTab tab,
        string heading,
        string emptyLine)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(tabs);
        var col = new VBoxContainer();
        col.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        workspace.AddChild(col);
        tabs.AddPage(tab, col);

        var hdr = new Label { Text = heading };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        var emptyLabel = new Label
        {
            Text = emptyLine,
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(emptyLabel, 14, AstralPalette.TextMuted);
        col.AddChild(emptyLabel);
        return (col, emptyLabel);
    }

    /// <summary>Adds the row a page's offers are centered in, <paramref name="separation"/> apart, and returns it.</summary>
    public static HBoxContainer AddCenteredRow(VBoxContainer page, int separation)
    {
        ArgumentNullException.ThrowIfNull(page);
        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        page.AddChild(center);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", separation);
        center.AddChild(row);
        return row;
    }
}
