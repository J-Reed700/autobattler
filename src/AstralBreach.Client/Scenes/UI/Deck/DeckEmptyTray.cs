using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The inset tray a tab shows in place of a list it has nothing for.</summary>
internal static class DeckEmptyTray
{
    /// <summary>A tray reading <paramref name="message"/>.</summary>
    public static PanelContainer Build(string message)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 84f)
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 16);
        margin.AddThemeConstantOverride("margin_bottom", 16);
        panel.AddChild(margin);

        var lbl = new Label
        {
            Text = message,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(lbl, 13, AstralPalette.TextMuted);
        margin.AddChild(lbl);

        return panel;
    }
}
