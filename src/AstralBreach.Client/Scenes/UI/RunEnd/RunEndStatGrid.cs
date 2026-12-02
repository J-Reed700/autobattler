using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The telemetry grid: each stat in its own inset tray, its label over its value in tabular mono.</summary>
internal sealed class RunEndStatGrid
{
    private readonly GridContainer _statsGrid;

    /// <summary>Builds the grid into <paramref name="rootCol"/>, empty until shown.</summary>
    public RunEndStatGrid(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Tabular Mono Telemetry Grid (3 columns x 2 rows)
        _statsGrid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _statsGrid.AddThemeConstantOverride("h_separation", 12);
        _statsGrid.AddThemeConstantOverride("v_separation", 12);
        rootCol.AddChild(_statsGrid);
    }

    /// <summary>Shows <paramref name="stats"/>, in order.</summary>
    public void Show(IReadOnlyList<RunEndStatModel> stats)
    {
        ArgumentNullException.ThrowIfNull(stats);
        NodeChildren.Clear(_statsGrid);
        foreach (RunEndStatModel stat in stats)
        {
            AddStatTray(_statsGrid, stat.Label, stat.Value, RunEndPalette.Of(stat.Tone));
        }
    }

    private static void AddStatTray(GridContainer grid, string label, string value, Color valueColor)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(220f, 70f)
        };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        grid.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var col = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        col.AddThemeConstantOverride("separation", 4);
        margin.AddChild(col);

        var titleLbl = new Label { Text = label, HorizontalAlignment = HorizontalAlignment.Center };
        AstralUiKit.StyleMonoLabel(titleLbl, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        col.AddChild(titleLbl);

        var valLbl = new Label { Text = value, HorizontalAlignment = HorizontalAlignment.Center };
        AstralUiKit.StyleMonoLabel(valLbl, 20, valueColor, bold: true);
        col.AddChild(valLbl);
    }
}
