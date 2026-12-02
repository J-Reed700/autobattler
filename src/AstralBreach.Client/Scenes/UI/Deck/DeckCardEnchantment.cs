using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The inset tray on a deck card's tile that names the enchantment the card carries, and what it does.</summary>
internal static class DeckCardEnchantment
{
    /// <summary>Adds <paramref name="enchantment"/>'s tray to <paramref name="col"/>.</summary>
    public static void Add(VBoxContainer col, DeckEnchantmentModel enchantment)
    {
        ArgumentNullException.ThrowIfNull(col);
        ArgumentNullException.ThrowIfNull(enchantment);
        var enchPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        enchPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        col.AddChild(enchPanel);

        var enchShell = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        enchShell.AddThemeConstantOverride("separation", 0);
        enchPanel.AddChild(enchShell);
        enchShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.FluxViolet, 2.0f, vertical: true));

        var enchMargin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        enchMargin.AddThemeConstantOverride("margin_left", 8);
        enchMargin.AddThemeConstantOverride("margin_right", 8);
        enchMargin.AddThemeConstantOverride("margin_top", 5);
        enchMargin.AddThemeConstantOverride("margin_bottom", 5);
        enchShell.AddChild(enchMargin);

        var enchCol = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        enchCol.AddThemeConstantOverride("separation", 2);
        enchMargin.AddChild(enchCol);

        var enchNameLbl = new Label { Text = enchantment.Name };
        AstralUiKit.StyleMonoLabel(enchNameLbl, 10, AstralPalette.FluxViolet, bold: true, letterSpacing: 1);
        enchCol.AddChild(enchNameLbl);

        if (enchantment.Description is { } description)
        {
            var enchDescRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            enchDescRich.SetGlossaryText(description, 11, AstralPalette.TextPrimary);
            enchCol.AddChild(enchDescRich);
        }
    }
}
