using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A schematic offer's tile: its badges, its art banner, its name and description, then its price and button.</summary>
internal static class MarketCardOfferTile
{
    public static PanelContainer Build(ArtLibrary art, MarketCardOfferModel offer, Action buy)
    {
        ArgumentNullException.ThrowIfNull(offer);
        Color typeColor = AstralPalette.ForCardType(offer.Type);
        Color rarityColor = AstralUiKit.ForCardRarity(offer.Rarity);
        bool sold = offer.Price.State == MarketOfferState.Sold;

        (PanelContainer panel, VBoxContainer col) = MarketOfferFrame.Create(
            offer.Exotic ? AstralPalette.AccentBrass : rarityColor,
            sold,
            minSize: new Vector2(220f, 248f));

        col.AddChild(TopRow(offer, typeColor, rarityColor));

        CardArtSubject subject = offer.Face.Art;
        Texture2D cardArt = art.ResolveCardArtwork(
            subject.Type, subject.DeployUnit, null, subject.Name, subject.Description, subject.StartingStage);
        col.AddChild(CardBannerBuilder.CreateArtBanner(cardArt, typeColor, 62f, sold ? BannerBrightness.Dimmed : BannerBrightness.Lit, AstralPalette.SurfaceElevated));

        var nameLbl = new Label { Text = offer.Face.Name, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, offer.Face.Upgraded ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        descRich.SetGlossaryText(offer.Face.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        col.AddChild(MarketOfferFooter.Create(offer.Price, buy));

        return panel;
    }

    private static HBoxContainer TopRow(MarketCardOfferModel offer, Color typeColor, Color rarityColor)
    {
        MarketCardBadgesModel badges = offer.Badges;
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);

        topRow.AddChild(CostSquare.Create(badges.Cost, badges.CostBelowPrinted ? CostTone.Reduced : CostTone.Printed));

        var spacer = new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        if (offer.Exotic)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(
                "EXOTIC",
                AstralPalette.AccentBrass,
                9,
                "Black-market cross-faction schematic."));

            if (badges.Faction is MarketFactionBadgeModel faction)
            {
                topRow.AddChild(AstralUiKit.CreateBadge(
                    faction.Text,
                    AstralPalette.ForFaction(faction.FactionTag),
                    9));
            }
        }

        if (badges.Rarity is { } rarity)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(rarity, rarityColor, 9));
        }

        topRow.AddChild(AstralUiKit.CreateBadge(badges.Type, typeColor, 9));
        return topRow;
    }
}
