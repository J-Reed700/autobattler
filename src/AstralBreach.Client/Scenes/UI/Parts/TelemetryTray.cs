using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A telemetry readout (an eyebrow over a value) set in a hairline inset tray, for a screen's header bar.</summary>
public static class TelemetryTray
{
    /// <summary>
    /// The tray, showing <paramref name="initialValue"/> under <paramref name="eyebrow"/> until the screen writes the
    /// snapshot's value into <paramref name="valueLabel"/>.
    /// </summary>
    public static PanelContainer Create(string eyebrow, string initialValue, out Label valueLabel, Color valueColor, int valueFontSize)
    {
        var box = new PanelContainer { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        box.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 6);
        margin.AddThemeConstantOverride("margin_bottom", 6);
        box.AddChild(margin);

        margin.AddChild(AstralUiKit.CreateTelemetryCell(eyebrow, initialValue, out valueLabel, valueColor, valueFontSize));
        return box;
    }
}
