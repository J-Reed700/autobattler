using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// The raised panel under an accent strip that every armory offer and deck card sits in. The vault's column shell
/// looks alike but is sized, tinted and padded differently.
/// </summary>
internal static class ArmoryCardShell
{
    /// <summary>
    /// Builds a shell of at least <paramref name="minSize"/>, filling its row's width or centered in it, and gives the
    /// column its content goes in.
    /// </summary>
    public static PanelContainer CreateCardShell(
        Color accentColor,
        Vector2 minSize,
        bool expandHorizontal,
        out VBoxContainer contentCol)
    {
        var card = new PanelContainer
        {
            CustomMinimumSize = minSize,
            SizeFlagsHorizontal = expandHorizontal ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkCenter
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 10));

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(accentColor, 2f));
        contentCol = AddContentColumn(shellCol);

        return card;
    }

    // The padded column under the accent strip that the shell's content goes in.
    private static VBoxContainer AddContentColumn(VBoxContainer shellCol)
    {
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 14);
        shellCol.AddChild(margin);

        var contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 8);
        margin.AddChild(contentCol);
        return contentCol;
    }
}
