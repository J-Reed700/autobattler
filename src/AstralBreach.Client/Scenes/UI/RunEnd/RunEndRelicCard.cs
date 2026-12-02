using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// A recovered relic's card on the run end's shelf: a strip in its rarity's color, its name and rarity, and what it
/// does, all of it in the tooltip too. It is drawn like the deck viewer's relic card (Deck/DeckRelicCard) but at the
/// shelf's fixed size, so the two are kept apart.
/// </summary>
internal static class RunEndRelicCard
{
    /// <summary>Builds <paramref name="relic"/>'s card.</summary>
    public static PanelContainer Build(RunEndRelicModel relic)
    {
        ArgumentNullException.ThrowIfNull(relic);
        Color rarityColor = RelicRarityColor.For(relic.Rarity);

        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(246f, 84f),
            MouseFilter = Control.MouseFilterEnum.Pass,
            TooltipText = relic.Tooltip
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 2, 1, 6));

        var shell = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        shell.AddThemeConstantOverride("separation", 0);
        card.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(rarityColor, 2.0f));

        VBoxContainer col = AddColumn(shell);
        AddHeaderRow(col, relic, rarityColor);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(relic.Description, fontSize: 11, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        return card;
    }

    private static VBoxContainer AddColumn(VBoxContainer shell)
    {
        var margin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        shell.AddChild(margin);

        var col = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        col.AddThemeConstantOverride("separation", 4);
        margin.AddChild(col);
        return col;
    }

    private static void AddHeaderRow(VBoxContainer col, RunEndRelicModel relic, Color rarityColor)
    {
        var hdrRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = relic.Name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            ClipText = true,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var rarityLbl = new Label
        {
            Text = relic.RarityBadge,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 9, rarityColor, bold: true, letterSpacing: 1);
        hdrRow.AddChild(rarityLbl);
    }
}
