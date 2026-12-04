using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The commander's hull, with its bar, and the run's Salvage: the pair of readouts every run screen's header hosts, so
/// a header never words, colors or seeds them its own way. The cells read nothing until <see cref="Show"/>.
/// </summary>
public sealed class HullSalvageReadout
{
    private readonly Label _hull;
    private readonly ColorRect _hullFill;
    private readonly Label _salvage;

    /// <summary>Builds the readouts at the end of <paramref name="row"/>, a rule <paramref name="ruleHeight"/> tall between them.</summary>
    public HullSalvageReadout(HBoxContainer row, int valueFontSize, float ruleHeight)
    {
        ArgumentNullException.ThrowIfNull(row);
        VBoxContainer hull = AstralUiKit.CreateTelemetryCell("HULL HP", string.Empty, out _hull, AstralPalette.HpGreen, valueFontSize);
        hull.AddChild(HullBar(out _hullFill));
        row.AddChild(Hoverable(hull, "Commander Hull Integrity (HP)"));
        row.AddChild(AstralUiKit.CreateVerticalRule(ruleHeight));
        VBoxContainer salvage = AstralUiKit.CreateTelemetryCell("SALVAGE", string.Empty, out _salvage, AstralPalette.AccentBrass, valueFontSize);
        row.AddChild(Hoverable(salvage, "Salvage Currency"));
    }

    /// <summary>Shows <paramref name="readout"/>.</summary>
    public void Show(HullSalvageModel readout)
    {
        ArgumentNullException.ThrowIfNull(readout);
        _hull.Text = readout.Hull;
        _hull.AddThemeColorOverride("font_color", readout.HullColor);
        _hullFill.Color = readout.HullColor;
        _hullFill.AnchorRight = readout.HullFill;
        _salvage.Text = readout.Salvage;
    }

    // A readout that takes the pointer, to show its tooltip.
    private static VBoxContainer Hoverable(VBoxContainer cell, string tooltip)
    {
        cell.MouseFilter = Control.MouseFilterEnum.Stop;
        cell.TooltipText = tooltip;
        return cell;
    }

    private static PanelContainer HullBar(out ColorRect fill)
    {
        var track = new PanelContainer { CustomMinimumSize = new Vector2(58f, 4f), MouseFilter = Control.MouseFilterEnum.Ignore };
        track.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 1));
        fill = new ColorRect { Color = AstralPalette.HpGreen, MouseFilter = Control.MouseFilterEnum.Ignore };
        fill.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        track.AddChild(fill);
        return track;
    }
}
