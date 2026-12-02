using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A gear module's card on the DRAFT GEAR tab: its rarity, name, stats and description, and CLAIM MODULE.</summary>
internal static class ArmoryGearCard
{
    /// <summary>Builds <paramref name="gear"/>'s card, whose CLAIM MODULE button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Build(ArmoryGearModel gear, Action claim)
    {
        ArgumentNullException.ThrowIfNull(gear);
        ArgumentNullException.ThrowIfNull(claim);
        Color rarityColor = AstralUiKit.ForItemRarity(gear.Rarity);

        PanelContainer card = ArmoryCardShell.CreateCardShell(
            rarityColor,
            new Vector2(390f, 300f),
            expandHorizontal: false,
            out VBoxContainer content);

        AddTopRow(content, gear.RarityBadge, rarityColor);
        AddNameAndStats(content, gear);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(gear.Description, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM MODULE", minHeight: 40f, fontSize: 13);
        claimBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        claimBtn.Pressed += claim;
        content.AddChild(claimBtn);

        return card;
    }

    private static void AddTopRow(VBoxContainer content, string rarityBadge, Color rarityColor)
    {
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(topRow);

        topRow.AddChild(CardBannerBuilder.CreateEmblemBadge(
            ArtRegistry.GetMapIcon("map_icon_armory"),
            rarityColor,
            34f));
        var eyebrow = new Label { Text = "CYBERNETIC GEAR", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.TextDim, 10);
        topRow.AddChild(eyebrow);

        topRow.AddChild(AstralUiKit.CreateBadge(rarityBadge, rarityColor, 9));
    }

    private static void AddNameAndStats(VBoxContainer content, ArmoryGearModel gear)
    {
        var nameLbl = new Label
        {
            Text = gear.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 18, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (gear.Stats is not null)
        {
            var statsLbl = new Label
            {
                Text = gear.Stats,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 11, AstralPalette.AccentBrassBright, bold: true);
            content.AddChild(statsLbl);
        }
    }
}
