using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The panel a full-screen run stop sits in, inset from the screen's edges: a brass strip along its top, then a matte
/// header bar. The screen adds <see cref="Root"/> to itself, fills <see cref="HeaderRow"/> with its title and readouts
/// and adds its body to <see cref="Column"/> under the bar.
/// </summary>
public sealed class HeaderedScreenPanel
{
    /// <summary>
    /// Builds the panel, inset by <paramref name="horizontalMargin"/> and <paramref name="verticalMargin"/> from the
    /// edges of whatever screen <see cref="Root"/> is added to.
    /// </summary>
    public HeaderedScreenPanel(int horizontalMargin, int verticalMargin)
    {
        Root = new MarginContainer();
        Root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        Root.AddThemeConstantOverride("margin_left", horizontalMargin);
        Root.AddThemeConstantOverride("margin_right", horizontalMargin);
        Root.AddThemeConstantOverride("margin_top", verticalMargin);
        Root.AddThemeConstantOverride("margin_bottom", verticalMargin);

        var mainPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        mainPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.Hairline, 3, 1, 16));
        Root.AddChild(mainPanel);

        Column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        Column.AddThemeConstantOverride("separation", 0);
        mainPanel.AddChild(Column);

        Column.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var headerBar = new PanelContainer();
        headerBar.AddThemeStyleboxOverride("panel", HeaderBarStyle.Create(14f));
        Column.AddChild(headerBar);

        HeaderRow = new HBoxContainer();
        HeaderRow.AddThemeConstantOverride("separation", 16);
        headerBar.AddChild(HeaderRow);
    }

    /// <summary>The full-rect margin holding the panel, for the screen to add to itself.</summary>
    public MarginContainer Root { get; }

    /// <summary>The panel's column: the strip and the header bar, then whatever body the screen adds.</summary>
    public VBoxContainer Column { get; }

    /// <summary>The header bar's row, for the screen's title and readouts.</summary>
    public HBoxContainer HeaderRow { get; }
}
