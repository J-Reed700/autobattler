using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>
/// The shell of one of the vault's columns: a tactical panel with a thin accent strip over its padded content. It looks
/// like the armory's card shell (Armory/ArmoryCardShell) but is sized, tinted and padded differently, so it stays its own.
/// </summary>
internal static class VaultColumnShell
{
    /// <summary>
    /// Creates a column whose strip is <paramref name="accentColor"/>, greyed out when <paramref name="disabled"/>, and
    /// hands back the column its content goes in.
    /// </summary>
    public static PanelContainer Create(Color accentColor, bool disabled, out VBoxContainer contentCol)
    {
        var card = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 330f),
            Modulate = disabled ? ReliquaryVaultPalette.ClosedColumnTint : Colors.White
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                disabled ? AstralPalette.SurfaceInset : AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: disabled ? 0 : 10));

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(accentColor, 2f));
        contentCol = AddContent(shellCol);
        return card;
    }

    private static VBoxContainer AddContent(VBoxContainer shellCol)
    {
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_top", 16);
        margin.AddThemeConstantOverride("margin_bottom", 18);
        shellCol.AddChild(margin);

        var contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 12);
        margin.AddChild(contentCol);
        return contentCol;
    }
}
