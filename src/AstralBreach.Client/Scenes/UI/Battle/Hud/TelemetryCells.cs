using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top bar's telemetry cells, each after a vertical rule: the act, the breach depth (hidden at depth 0), the
/// commander's hull and the salvage, the wave (eyebrow, mono count and next wave suffix) and the phase.
/// </summary>
internal sealed class TelemetryCells
{
    private const float RuleHeight = 26f;
    private const int ValueFontSize = 13;

    private readonly Label _act;
    private readonly VBoxContainer _depthCell;
    private readonly ColorRect _depthRule;
    private readonly Label _depth;
    private readonly HullSalvageReadout _hullSalvage;
    private readonly Label _wave;
    private readonly Label _waveSuffix;
    private readonly Label _phase;

    /// <summary>Builds the cells at the end of <paramref name="row"/>.</summary>
    public TelemetryCells(HBoxContainer row)
    {
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        row.AddChild(AstralUiKit.CreateTelemetryCell("ACT", $"1/{RuleFigures.Current.Run.LastAct}", out _act, AstralPalette.TextPrimary, ValueFontSize));

        _depthCell = AstralUiKit.CreateTelemetryCell("BREACH", string.Empty, out _depth, AstralPalette.AccentBrass, ValueFontSize);
        _depthCell.MouseFilter = Control.MouseFilterEnum.Stop;
        _depthCell.Visible = false;
        _depthRule = AstralUiKit.CreateVerticalRule(RuleHeight);
        _depthRule.Visible = false;
        row.AddChild(_depthRule);
        row.AddChild(_depthCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        _hullSalvage = new HullSalvageReadout(row, ValueFontSize, RuleHeight);

        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        BuildWaveCell(row, out _wave, out _waveSuffix);

        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        row.AddChild(AstralUiKit.CreateTelemetryCell("PHASE", "COMMAND · P1", out _phase, AstralPalette.PlayerAccent, ValueFontSize));
    }

    /// <summary>Shows the run's act and breach depth.</summary>
    public void ShowRun(RunReadings run)
    {
        Paint(_act, run.Act, run.ActTone);

        bool showDepth = run.Depth is not null;
        _depthCell.Visible = showDepth;
        _depthRule.Visible = showDepth;
        if (run.Depth is { } depth)
        {
            Paint(_depth, depth.Text, depth.IsHarsh ? BattleTone.EnemyAccent : BattleTone.AccentBrass);
            _depthCell.TooltipText = depth.Tooltip;
        }
    }

    /// <summary>Shows the commander's hull and the run's Salvage.</summary>
    public void ShowHullSalvage(HullSalvageModel readout) => _hullSalvage.Show(readout);

    public void ShowPhase(PhaseReading phase) => Paint(_phase, phase.Text, phase.Tone);

    public void ShowWave(WaveReading wave)
    {
        _wave.Text = wave.Count;
        Paint(_waveSuffix, wave.Suffix, wave.SuffixTone);
    }

    private static void Paint(Label label, string text, BattleTone tone)
    {
        label.Text = text;
        label.AddThemeColorOverride("font_color", BattleScreenPalette.Of(tone));
    }

    private static void BuildWaveCell(HBoxContainer row, out Label count, out Label suffix)
    {
        var column = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        column.AddThemeConstantOverride("separation", 1);
        row.AddChild(column);

        var eyebrow = new Label { Text = "WAVE", MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(eyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        column.AddChild(eyebrow);

        var countRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        countRow.AddThemeConstantOverride("separation", 0);
        column.AddChild(countRow);

        count = new Label { Text = "1/1", MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(count, ValueFontSize, AstralPalette.TextPrimary, bold: true);
        countRow.AddChild(count);

        suffix = new Label { Text = " · FINAL", MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(suffix, 11, AstralPalette.TextDim, bold: false);
        countRow.AddChild(suffix);
    }
}
