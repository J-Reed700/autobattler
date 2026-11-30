using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The panel a full-screen run stop sits in, inset from the screen's edges: a brass strip along its top, then a matte
/// header bar. The screen adds <see cref="Root"/> to itself, fills <see cref="HeaderRow"/> with its title and readouts
/// and adds its body to <see cref="Column"/> under the bar. The panel fills the margin unless the screen sizes
/// <see cref="Panel"/>.
/// </summary>
public sealed class HeaderedScreenPanel
{
    /// <summary>
    /// Builds the panel, filled with <paramref name="fill"/> and inset by <paramref name="horizontalMargin"/> and
    /// <paramref name="verticalMargin"/> from the edges of whatever screen <see cref="Root"/> is added to.
    /// </summary>
    public HeaderedScreenPanel(int horizontalMargin, int verticalMargin, Color fill)
    {
        Root = new MarginContainer();
        Root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        Root.AddThemeConstantOverride("margin_left", horizontalMargin);
        Root.AddThemeConstantOverride("margin_right", horizontalMargin);
        Root.AddThemeConstantOverride("margin_top", verticalMargin);
        Root.AddThemeConstantOverride("margin_bottom", verticalMargin);

        Panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        Panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(fill, AstralPalette.HairlineStrong, 3, 1, 18));
        Root.AddChild(Panel);

        Column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        Column.AddThemeConstantOverride("separation", 0);
        Panel.AddChild(Column);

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

    /// <summary>The panel inside <see cref="Root"/>, which fills it unless the screen sizes the panel.</summary>
    public PanelContainer Panel { get; }

    /// <summary>The panel's column: the strip and the header bar, then whatever body the screen adds.</summary>
    public VBoxContainer Column { get; }

    /// <summary>The header bar's row, for the screen's title and readouts.</summary>
    public HBoxContainer HeaderRow { get; }
}
