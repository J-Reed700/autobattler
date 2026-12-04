using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The heading over one of the market's sections, ruled off below it.</summary>
internal static class MarketSectionHeader
{
    /// <summary>A heading with nothing at its end, which lets the pointer through to what lies behind it.</summary>
    public static VBoxContainer Create(string title) => Build(title, trailingAction: null);

    /// <summary>A heading with <paramref name="trailingAction"/> at its end, which takes the pointer.</summary>
    public static VBoxContainer WithAction(string title, Control trailingAction)
    {
        ArgumentNullException.ThrowIfNull(trailingAction);
        return Build(title, trailingAction);
    }

    private static VBoxContainer Build(string title, Control? trailingAction)
    {
        var col = new VBoxContainer
        {
            MouseFilter = trailingAction is null ? Control.MouseFilterEnum.Ignore : Control.MouseFilterEnum.Pass
        };
        col.AddThemeConstantOverride("separation", 4);

        var row = new HBoxContainer
        {
            MouseFilter = trailingAction is null ? Control.MouseFilterEnum.Ignore : Control.MouseFilterEnum.Pass
        };
        row.AddThemeConstantOverride("separation", 12);
        col.AddChild(row);

        var label = new Label
        {
            Text = title,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Bottom,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleEyebrowLabel(label, AstralPalette.TextSecondary, 11);
        row.AddChild(label);

        if (trailingAction is not null)
        {
            row.AddChild(trailingAction);
        }

        col.AddChild(new HSeparator { MouseFilter = Control.MouseFilterEnum.Ignore });
        return col;
    }
}
