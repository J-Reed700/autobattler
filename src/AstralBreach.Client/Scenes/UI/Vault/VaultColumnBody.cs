using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The lines every vault column ends with: a title, its description in an inset tray, and its button at the foot.</summary>
internal static class VaultColumnBody
{
    /// <summary>Adds a column's <paramref name="title"/> in <paramref name="color"/>.</summary>
    public static void AddTitle(VBoxContainer content, string title, Color color)
    {
        var titleLbl = new Label
        {
            Text = title,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 17, color, bold: true);
        content.AddChild(titleLbl);
    }

    /// <summary>Adds the inset tray holding the column's <paramref name="description"/>.</summary>
    public static void AddDescription(VBoxContainer content, string description)
    {
        var tray = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        tray.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        tray.AddChild(margin);

        var rich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        rich.SetGlossaryText(description, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        margin.AddChild(rich);

        content.AddChild(tray);
    }

    /// <summary>Adds a spacer that pushes <paramref name="button"/> to the column's foot, then the button across the column.</summary>
    public static void AddFooterButton(VBoxContainer content, Button button)
    {
        var spacer = new Control { SizeFlagsVertical = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        content.AddChild(spacer);

        button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        content.AddChild(button);
    }
}
