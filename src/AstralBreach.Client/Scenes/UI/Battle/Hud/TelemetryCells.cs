using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top bar's telemetry cells, each after a vertical rule: the act, the breach depth (hidden at depth 0), the
/// commander's hull with its bar, the salvage, the wave (eyebrow, mono count and next wave suffix) and the phase.
/// </summary>
internal sealed class TelemetryCells
{
    private const float RuleHeight = 26f;
    private const int ValueFontSize = 13;

    private readonly Label _act;
    private readonly VBoxContainer _depthCell;
    private readonly ColorRect _depthRule;
    private readonly Label _depth;
    private readonly Label _hull;
    private readonly ColorRect _hullFill;
    private readonly Label _salvage;
    private readonly Label _wave;
    private readonly Label _waveSuffix;
    private readonly Label _phase;

    /// <summary>Builds the cells at the end of <paramref name="row"/>.</summary>
    public TelemetryCells(HBoxContainer row)
    {
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        row.AddChild(AstralUiKit.CreateTelemetryCell("ACT", "1/3", out _act, AstralPalette.TextPrimary, ValueFontSize));

        _depthCell = AstralUiKit.CreateTelemetryCell("DEPTH", "0", out _depth, AstralPalette.AccentBrass, ValueFontSize);
        _depthCell.MouseFilter = Control.MouseFilterEnum.Stop;
        _depthCell.Visible = false;
        _depthRule = AstralUiKit.CreateVerticalRule(RuleHeight);
        _depthRule.Visible = false;
        row.AddChild(_depthRule);
        row.AddChild(_depthCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        row.AddChild(BuildHullCell(out _hull, out _hullFill));

        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        row.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", "80", out _salvage, AstralPalette.AccentBrass, ValueFontSize));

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
            Paint(_depth, depth.Text, depth.Tone);
            _depthCell.TooltipText = depth.Tooltip;
        }
    }

    public void ShowHull(HullReading hull)
    {
        Paint(_hull, hull.Text, hull.Tone);
        _hullFill.Color = BattleScreenPalette.Of(hull.Tone);
        _hullFill.AnchorRight = hull.Fill;
    }

    public void ShowSalvage(int salvage) => _salvage.Text = salvage.ToString();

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

    private static VBoxContainer BuildHullCell(out Label value, out ColorRect fill)
    {
        VBoxContainer cell = AstralUiKit.CreateTelemetryCell("HP", "80/80", out value, AstralPalette.HpGreen, ValueFontSize);
        var track = new PanelContainer { CustomMinimumSize = new Vector2(58f, 4f), MouseFilter = Control.MouseFilterEnum.Ignore };
        track.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 1));
        fill = new ColorRect { Color = AstralPalette.HpGreen, MouseFilter = Control.MouseFilterEnum.Ignore };
        fill.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        track.AddChild(fill);
        cell.AddChild(track);
        return cell;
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
