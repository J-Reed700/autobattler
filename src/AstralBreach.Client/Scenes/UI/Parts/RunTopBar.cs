using AstralBreach.Application.Snapshots;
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
    private readonly Label _hpLabel;
    private readonly Label _salvageLabel;

    /// <summary>A bar titled <paramref name="title"/>, showing placeholder readouts until <see cref="Show"/>.</summary>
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

        Row.AddChild(AstralUiKit.CreateTelemetryCell("ACT", "1/3", out _actLabel, AstralPalette.TextPrimary, 14));
        Row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        Row.AddChild(AstralUiKit.CreateTelemetryCell("HULL HP", "75/75", out _hpLabel, AstralPalette.HpGreen, 14));
        Row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        Row.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", "0 ◈", out _salvageLabel, AstralPalette.AccentBrass, 14));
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
        _hpLabel.Text = $"{snapshot.Commander.CurrentHp}/{snapshot.Commander.MaxHp}";
        _hpLabel.AddThemeColorOverride("font_color", HullColor.For(snapshot.Commander.CurrentHp, snapshot.Commander.MaxHp));
        _salvageLabel.Text = $"{snapshot.Inventory.Salvage} ◈";
    }
}
