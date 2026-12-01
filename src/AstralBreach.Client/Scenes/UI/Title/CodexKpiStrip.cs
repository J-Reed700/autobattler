using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The run codex's strip of lifetime figures: runs, victories, win rate and best depth.</summary>
internal sealed class CodexKpiStrip
{
    private readonly Label _runs;
    private readonly Label _victories;
    private readonly Label _winRate;
    private readonly Label _bestDepth;

    /// <summary>Builds the strip, showing no runs yet, into the codex's <paramref name="column"/>.</summary>
    public CodexKpiStrip(VBoxContainer column)
    {
        // Crisp Mono KPI Stat Strip
        var kpiPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        kpiPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
        column.AddChild(kpiPanel);

        var kpiMargin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        kpiMargin.AddThemeConstantOverride("margin_left", 18);
        kpiMargin.AddThemeConstantOverride("margin_right", 18);
        kpiMargin.AddThemeConstantOverride("margin_top", 10);
        kpiMargin.AddThemeConstantOverride("margin_bottom", 10);
        kpiPanel.AddChild(kpiMargin);

        var statsRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        statsRow.AddThemeConstantOverride("separation", 16);
        kpiMargin.AddChild(statsRow);

        _runs = AddCell(statsRow, "RUNS", "0", AstralPalette.TextPrimary);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));
        _victories = AddCell(statsRow, "VICTORIES", "0", AstralPalette.HpGreen);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));
        _winRate = AddCell(statsRow, "WIN RATE", "0%", AstralPalette.TextPrimary);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));
        _bestDepth = AddCell(statsRow, "BEST DEPTH", "NONE", AstralPalette.AccentBrass);
    }

    /// <summary>Shows <paramref name="kpis"/>.</summary>
    public void Show(CodexKpisModel kpis)
    {
        ArgumentNullException.ThrowIfNull(kpis);
        _runs.Text = kpis.Runs;
        _victories.Text = kpis.Victories;
        _winRate.Text = kpis.WinRate;
        _bestDepth.Text = kpis.BestDepth;
    }

    private static Label AddCell(HBoxContainer statsRow, string eyebrow, string initialValue, Color valueColor)
    {
        VBoxContainer cell = AstralUiKit.CreateTelemetryCell(
            eyebrow,
            initialValue,
            out Label value,
            valueColor,
            valueFontSize: 18);
        cell.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        statsRow.AddChild(cell);
        return value;
    }
}
