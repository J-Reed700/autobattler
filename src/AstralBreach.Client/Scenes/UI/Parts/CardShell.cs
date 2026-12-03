using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>The raised panel under an accent strip that an offer, a deck card or a vault column sits in.</summary>
internal static class CardShell
{
    // Greys out a shell that holds nothing.
    private static readonly Color ClosedTint = new(0.68f, 0.70f, 0.75f, 0.62f);

    /// <summary>Builds the shell <paramref name="look"/> describes, and gives the column its content goes in.</summary>
    public static PanelContainer Create(CardShellModel look, out VBoxContainer contentCol)
    {
        ArgumentNullException.ThrowIfNull(look);
        bool closed = look.State == CardShellState.Closed;
        var card = new PanelContainer
        {
            CustomMinimumSize = look.MinSize,
            SizeFlagsHorizontal = look.Width == CardShellWidth.Fill ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkCenter,
            Modulate = closed ? ClosedTint : Colors.White
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                closed ? AstralPalette.SurfaceInset : AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: closed ? 0 : 10));

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(look.Accent, 2f));
        contentCol = AddContentColumn(shellCol, look.Padding);
        return card;
    }

    // The padded column under the accent strip that the shell's content goes in.
    private static VBoxContainer AddContentColumn(VBoxContainer shellCol, CardShellPadding padding)
    {
        bool roomy = padding == CardShellPadding.Roomy;
        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", roomy ? 18 : 14);
        margin.AddThemeConstantOverride("margin_right", roomy ? 18 : 14);
        margin.AddThemeConstantOverride("margin_top", roomy ? 16 : 12);
        margin.AddThemeConstantOverride("margin_bottom", roomy ? 18 : 14);
        shellCol.AddChild(margin);

        var contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", roomy ? 12 : 8);
        margin.AddChild(contentCol);
        return contentCol;
    }
}
