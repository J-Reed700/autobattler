using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The bar across the top of a full-screen run stop: the stop's title, then the act, the commander's hull and the
/// Salvage. A screen with more to show adds it to <see cref="Row"/> after them.
/// </summary>
public sealed class RunTopBar
{
    private readonly Label _actLabel;
    private readonly HullSalvageReadout _hullSalvage;

    /// <summary>A bar titled <paramref name="title"/>, showing nothing for the hull and Salvage until <see cref="Show"/>.</summary>
    public RunTopBar(string title)
    {
        Panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        Panel.AddThemeStyleboxOverride("panel", HeaderBarStyle.Create(10f));

        Row = new HBoxContainer();
        Row.AddThemeConstantOverride("separation", 14);
        Panel.AddChild(Row);

        var barTitle = new Label
        {
            Text = title,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(barTitle, 17, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        Row.AddChild(barTitle);

        Row.AddChild(AstralUiKit.CreateTelemetryCell("ACT", $"1/{RuleFigures.Current.Run.LastAct}", out _actLabel, AstralPalette.TextPrimary, 14));
        Row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        _hullSalvage = new HullSalvageReadout(Row, 14, 24f);
    }

    /// <summary>The bar itself, for the screen to place.</summary>
    public PanelContainer Panel { get; }

    /// <summary>The bar's row of readouts.</summary>
    public HBoxContainer Row { get; }

    /// <summary>Writes the act, hull and Salvage from <paramref name="snapshot"/> into the readouts.</summary>
    public void Show(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _actLabel.Text = $"{snapshot.Progress.ActNumber}/{snapshot.Progress.TotalActs}";
        _hullSalvage.Show(HullSalvageMapper.For(snapshot));
    }
}
