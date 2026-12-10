using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// A Unit or Banner deck card's row on the enchant tab: its art, its cost and title, its type, any enchantment it
/// carries, and its description, then its SELECT button.
/// </summary>
internal static class ForgeEnchantCardRow
{
    /// <summary>The row, its SELECT button calling <paramref name="pick"/> with the card's run card id.</summary>
    public static (PanelContainer Panel, Button Select) Build(ArtLibrary art, ForgeEnchantCardModel row, Action<RunCardId> pick)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(pick);
        ForgeCardModel card = row.Card;
        (PanelContainer panel, HBoxContainer content) = ForgeListRow.Create(76f);

        ForgeCardPortrait.AddFramed(art, content, card.Portrait, 48f);

        var textCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        textCol.AddThemeConstantOverride("separation", 4);
        content.AddChild(textCol);
        AddHeader(textCol, row);

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        descRich.SetGlossaryText(card.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        textCol.AddChild(descRich);

        RunCardId runCardId = card.RunCardId;
        Button selectBtn = ForgeListRow.AddSelect(content, () => pick(runCardId));
        return (panel, selectBtn);
    }

    private static void AddHeader(VBoxContainer textCol, ForgeEnchantCardModel row)
    {
        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 6);
        textCol.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = row.CostedName,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        hdrRow.AddChild(AstralUiKit.CreateBadge(row.Card.TypeBadge, AstralPalette.ForCardType(row.Card.Type), 9));

        if (row.Card.EnchantmentBadge is string enchantment)
        {
            hdrRow.AddChild(AstralUiKit.CreateBadge(
                enchantment,
                AstralPalette.FluxViolet,
                9,
                "Applying a new Foundry Enchantment will overwrite the current enchantment."));
        }
    }
}
