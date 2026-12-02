using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The recessed panel of a dossier card, with its accent down its left edge, around the card's column.</summary>
internal static class DossierCardShell
{
    /// <summary>A card panel edged with <paramref name="edge"/>, around a column whose items are <paramref name="separation"/> apart.</summary>
    public static (PanelContainer Panel, VBoxContainer Column) Create(Color edge, int separation)
    {
        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        style.BorderWidthLeft = 2;
        style.BorderColor = edge;
        panel.AddThemeStyleboxOverride("panel", style);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        column.AddThemeConstantOverride("separation", separation);
        margin.AddChild(column);
        return (panel, column);
    }
}
