using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// An expedition's row in the run codex: a strip and outcome in victory's green or defeat's red, the commander, then
/// the expedition's figures.
/// </summary>
internal static class CodexRunRow
{
    /// <summary>The row of <paramref name="run"/>, for the codex's list.</summary>
    public static PanelContainer Create(CodexRunRowModel run)
    {
        ArgumentNullException.ThrowIfNull(run);
        Color outcomeColor = run.Victory ? AstralPalette.HpGreen : AstralPalette.EnemyAccent;
        var rowPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        rowPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());

        var rowContainer = new HBoxContainer();
        rowContainer.AddThemeConstantOverride("separation", 0);
        rowPanel.AddChild(rowContainer);

        rowContainer.AddChild(AstralUiKit.CreateAccentStrip(outcomeColor, 2.0f, vertical: true));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        rowContainer.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);
        AddLabels(row, run, outcomeColor);
        return rowPanel;
    }

    private static void AddLabels(HBoxContainer row, CodexRunRowModel run, Color outcomeColor)
    {
        var outcomeLbl = new Label
        {
            Text = run.Outcome,
            CustomMinimumSize = new Vector2(68.0f, 0.0f),
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(outcomeLbl, fontSize: 11, color: outcomeColor, bold: true, letterSpacing: 1);
        row.AddChild(outcomeLbl);

        var commanderLbl = new Label
        {
            Text = run.Commander,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(commanderLbl, fontSize: 13, color: AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(commanderLbl);

        CodexRunFiguresModel figures = run.Figures;
        row.AddChild(Figure(figures.Depth, 72.0f, AstralPalette.TextSecondary));
        row.AddChild(Figure(figures.Act, 64.0f, AstralPalette.TextSecondary));
        row.AddChild(Figure(figures.Mode, 72.0f, AstralPalette.TextMuted));
        row.AddChild(Figure(figures.Record, 80.0f, AstralPalette.TextSecondary));
        row.AddChild(Figure(figures.Seed, 130.0f, AstralPalette.TextDim));
    }

    // A figure at the row's right, in its column's width.
    private static Label Figure(string text, float width, Color color)
    {
        var figure = new Label
        {
            Text = text,
            CustomMinimumSize = new Vector2(width, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(figure, fontSize: 11, color: color);
        return figure;
    }
}
