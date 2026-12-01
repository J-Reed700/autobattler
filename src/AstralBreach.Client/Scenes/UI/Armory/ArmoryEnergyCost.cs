using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A schematic's Energy cost in a small cyan square, at the start of its tile's top row.</summary>
internal static class ArmoryEnergyCost
{
    /// <summary>The square showing <paramref name="costText"/>, e.g. "2" or "X".</summary>
    public static PanelContainer CreateEnergyCostSquare(string costText)
    {
        var square = new PanelContainer
        {
            CustomMinimumSize = new Vector2(32f, 32f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        square.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.ShieldCyan, 2));

        var lbl = new Label
        {
            Text = costText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(lbl, 13, AstralPalette.ShieldCyan, bold: true);
        square.AddChild(lbl);

        return square;
    }
}
