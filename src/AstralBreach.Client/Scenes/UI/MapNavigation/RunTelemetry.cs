using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The header bar's readouts, a rule between each: the commander's hull, the Salvage, the floor, and the breach depth,
/// which shows on a breach run only.
/// </summary>
internal sealed class RunTelemetry
{
    private const int ValueFontSize = 14;

    private readonly Label _hull;
    private readonly Label _salvage;
    private readonly Label _floor;
    private readonly ColorRect _depthRule;
    private readonly VBoxContainer _depthCell;
    private readonly Label _depth;

    /// <summary>Builds the readouts at the end of <paramref name="row"/>, the breach depth hidden.</summary>
    public RunTelemetry(HBoxContainer row)
    {
        row.AddChild(Cell("HULL HP", "75/75", AstralPalette.HpGreen, "Commander Hull Integrity (HP)", out _hull));
        row.AddChild(AstralUiKit.CreateVerticalRule(ActMapHud.RuleHeight));
        row.AddChild(Cell("SALVAGE", "80 ◈", AstralPalette.AccentBrass, "Salvage Currency", out _salvage));
        row.AddChild(AstralUiKit.CreateVerticalRule(ActMapHud.RuleHeight));
        row.AddChild(Cell("SECTOR", "FLOOR 0 / 12", AstralPalette.TextPrimary, "Current Act & Sector Floor Progress", out _floor));

        _depthRule = AstralUiKit.CreateVerticalRule(ActMapHud.RuleHeight);
        _depthRule.Visible = false;
        row.AddChild(_depthRule);

        _depthCell = Cell("BREACH", "DEPTH 0", AstralPalette.AccentBrass, "Breach Depth Modifiers", out _depth);
        _depthCell.Visible = false;
        row.AddChild(_depthCell);
    }

    /// <summary>Shows <paramref name="telemetry"/>, the hull colored by how much of it is left.</summary>
    public void Show(TelemetryModel telemetry)
    {
        _hull.Text = telemetry.Hull.Text;
        _hull.AddThemeColorOverride("font_color", HullColor.For(telemetry.Hull.CurrentHp, telemetry.Hull.MaxHp));
        _salvage.Text = telemetry.Salvage;
        _floor.Text = telemetry.Floor;
        ShowDepth(telemetry.Depth);
    }

    // Off a breach run the depth readout and its rule hide, keeping what they last read.
    private void ShowDepth(DepthReadout? depth)
    {
        _depthCell.Visible = depth is not null;
        _depthRule.Visible = depth is not null;
        if (depth is null)
        {
            return;
        }

        _depth.Text = depth.Text;
        _depth.AddThemeColorOverride("font_color", depth.IsHarsh ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass);
        _depthCell.TooltipText = depth.Tooltip;
    }

    // A readout that takes the pointer, to show its tooltip, reading initial until it is shown the run.
    private static VBoxContainer Cell(string eyebrow, string initial, Color valueColor, string tooltip, out Label value)
    {
        VBoxContainer cell = AstralUiKit.CreateTelemetryCell(eyebrow, initial, out value, valueColor, valueFontSize: ValueFontSize);
        cell.MouseFilter = Control.MouseFilterEnum.Stop;
        cell.TooltipText = tooltip;
        return cell;
    }
}
