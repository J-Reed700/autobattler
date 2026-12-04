using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A Forge Enchantment's row on the enchant tab: its marked name and description, then its SELECT button.</summary>
internal static class ForgeEnchantmentRow
{
    /// <summary>The row, its SELECT button calling <paramref name="pick"/> with the enchantment.</summary>
    public static (PanelContainer Panel, Button Select) Build(ForgeEnchantmentModel enchantment, Action<EnchantmentDefId> pick)
    {
        ArgumentNullException.ThrowIfNull(enchantment);
        ArgumentNullException.ThrowIfNull(pick);
        (PanelContainer panel, HBoxContainer row) = ForgeListRow.Create(70f);

        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 4);
        row.AddChild(col);

        var nameLbl = new Label { Text = enchantment.Title };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        descRich.SetGlossaryText(enchantment.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        EnchantmentDefId id = enchantment.Id;
        Button selectBtn = ForgeListRow.AddSelect(row, () => pick(id));
        return (panel, selectBtn);
    }
}
