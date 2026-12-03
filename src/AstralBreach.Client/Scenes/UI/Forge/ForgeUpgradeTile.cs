using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// A deck card's tile on the upgrade tab: its cost now and after the upgrade, its art, its upgraded name, its
/// description and any enchantment it carries, then its SELECT button.
/// </summary>
internal static class ForgeUpgradeTile
{
    /// <summary>The tile, its SELECT button calling <paramref name="pick"/> with the card's run card id.</summary>
    public static (PanelContainer Panel, Button Select) Build(ArtLibrary art, ForgeUpgradeTileModel tile, Action<RunCardId> pick)
    {
        ArgumentNullException.ThrowIfNull(tile);
        ArgumentNullException.ThrowIfNull(pick);
        ForgeCardModel card = tile.Card;
        Color typeColor = AstralPalette.ForCardType(card.Type);

        // The selection's restyle, which runs as soon as the tile is shown, gives the panel its style.
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(210f, 248f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        VBoxContainer col = AddFrame(panel, typeColor);
        AddTopRow(col, tile, typeColor);
        ForgeCardPortrait.AddBanner(art, col, card.Portrait, 58f);
        AddNameRow(col, tile);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        if (card.EnchantmentBadge is string enchantment)
        {
            col.AddChild(AstralUiKit.CreateBadge(enchantment, AstralPalette.FluxViolet, 9));
        }

        Button selectBtn = AstralUiKit.CreateSecondaryButton(ForgeSelectionText.Pick(picked: false), minHeight: 32f, fontSize: 11);
        RunCardId runCardId = card.RunCardId;
        selectBtn.Pressed += () => pick(runCardId);
        col.AddChild(selectBtn);
        return (panel, selectBtn);
    }

    private static VBoxContainer AddFrame(PanelContainer panel, Color typeColor)
    {
        var stack = new VBoxContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        stack.AddThemeConstantOverride("separation", 0);
        panel.AddChild(stack);
        stack.AddChild(AstralUiKit.CreateAccentStrip(typeColor, 2f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        stack.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);
        return col;
    }

    private static void AddTopRow(VBoxContainer col, ForgeUpgradeTileModel tile, Color typeColor)
    {
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(topRow);

        topRow.AddChild(CostSquare.Upgrade(tile.CostNow, tile.CostAfter));

        var spacer = new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        topRow.AddChild(AstralUiKit.CreateBadge(tile.Card.TypeBadge, typeColor, 9));
    }

    private static void AddNameRow(VBoxContainer col, ForgeUpgradeTileModel tile)
    {
        var nameRow = new HBoxContainer();
        nameRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(nameRow);

        var nameLbl = new Label
        {
            Text = tile.UpgradedName,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        nameRow.AddChild(nameLbl);

        if (tile.RarityBadge is string rarity)
        {
            nameRow.AddChild(AstralUiKit.CreateBadge(rarity, AstralUiKit.ForCardRarity(tile.Rarity), 9));
        }
    }
}
