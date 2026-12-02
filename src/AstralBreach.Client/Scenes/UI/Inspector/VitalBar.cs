using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A vital bar: its caption and readout over a thin bar filled in its color.</summary>
internal static class VitalBar
{
    /// <summary>The bar of <paramref name="bar"/>.</summary>
    public static Control Create(VitalBarModel bar)
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 2);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddChild(row);

        Label caption = DossierLabels.Mono(bar.Caption, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        caption.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(caption);

        Label readout = DossierLabels.Mono(bar.Readout, 11, AstralPalette.TextPrimary, bold: true, letterSpacing: 0);
        readout.HorizontalAlignment = HorizontalAlignment.Right;
        row.AddChild(readout);

        var progress = new ProgressBar
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            MinValue = 0,
            MaxValue = bar.Max,
            Value = bar.Value,
            ShowPercentage = false,
            CustomMinimumSize = new Vector2(0, 6)
        };

        StyleBoxFlat track = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        StyleBoxFlat fill = AstralUiKit.MakeTacticalPanel(bar.Fill, bar.Fill, cornerRadius: 2, borderWidth: 0, shadowSize: 0);

        progress.AddThemeStyleboxOverride("background", track);
        progress.AddThemeStyleboxOverride("fill", fill);
        box.AddChild(progress);

        return box;
    }
}
