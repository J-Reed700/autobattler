using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A unit's stat grid: four cells to a row, each a stat's key over its value.</summary>
internal static class UnitStatGrid
{
    /// <summary>Adds the grid of <paramref name="cells"/> to the end of <paramref name="parent"/>.</summary>
    public static void AddTo(Container parent, IReadOnlyList<StatCellModel> cells)
    {
        // Tabular IBM Plex Mono Stat Grid inside recessed AstralUiKit.MakeInsetTrayStyle() cells
        var statsGrid = new GridContainer
        {
            Columns = 4,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        statsGrid.AddThemeConstantOverride("h_separation", 4);
        statsGrid.AddThemeConstantOverride("v_separation", 4);
        parent.AddChild(statsGrid);

        foreach (StatCellModel cell in cells)
        {
            statsGrid.AddChild(Cell(cell));
        }
    }

    private static PanelContainer Cell(StatCellModel cell)
    {
        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        panel.AddThemeStyleboxOverride("panel", style);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_right", 4);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        panel.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        vbox.AddThemeConstantOverride("separation", 1);
        margin.AddChild(vbox);

        vbox.AddChild(Centered(DossierLabels.Mono(cell.Key, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1)));
        vbox.AddChild(Centered(DossierLabels.Mono(cell.Value, 12, cell.Ink, bold: true, letterSpacing: 0)));
        return panel;
    }

    private static Label Centered(Label label)
    {
        label.HorizontalAlignment = HorizontalAlignment.Center;
        return label;
    }
}
