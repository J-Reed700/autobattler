using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// The tile of a gear module or relic on offer: its emblem, name and badges, its description, then its price and
/// button. One builds the tiles of one kind, which names the kind's badge and picks its emblem.
/// </summary>
internal sealed class MarketEmblemOfferTile
{
    private readonly ArtLibrary _art;
    private readonly string _kindBadge;
    private readonly Color _kindColor;
    private readonly Func<string?, string?, string> _emblemKey;

    /// <summary>Builds tiles badged <paramref name="kindBadge"/>, whose emblem's art key comes from the offer's name and description.</summary>
    public MarketEmblemOfferTile(ArtLibrary art, string kindBadge, Color kindColor, Func<string?, string?, string> emblemKey)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(kindBadge);
        ArgumentNullException.ThrowIfNull(emblemKey);
        _kindBadge = kindBadge;
        _kindColor = kindColor;
        _emblemKey = emblemKey;
    }

    public PanelContainer Build(MarketEmblemFaceModel face, Color rarityColor, MarketOfferPriceModel price, Action buy)
    {
        ArgumentNullException.ThrowIfNull(face);
        ArgumentNullException.ThrowIfNull(price);
        (PanelContainer panel, VBoxContainer col) = MarketOfferFrame.Create(
            rarityColor,
            price.State == MarketOfferState.Sold,
            minSize: new Vector2(220f, 174f));

        col.AddChild(HeaderRow(face, rarityColor));

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(face.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        col.AddChild(MarketOfferFooter.Create(price, buy));

        return panel;
    }

    private HBoxContainer HeaderRow(MarketEmblemFaceModel face, Color rarityColor)
    {
        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        hdrRow.AddChild(CardBannerBuilder.CreateEmblemBadge(_art.GetCardArt(_emblemKey(face.Name, face.Description)), rarityColor, 38f));

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);
        hdrRow.AddChild(titleCol);

        var nameLbl = new Label { Text = face.Name, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        titleCol.AddChild(nameLbl);

        var badgeRow = new HBoxContainer();
        badgeRow.AddThemeConstantOverride("separation", 6);
        titleCol.AddChild(badgeRow);

        badgeRow.AddChild(AstralUiKit.CreateBadge(face.RarityBadge, rarityColor, 9));
        badgeRow.AddChild(AstralUiKit.CreateBadge(_kindBadge, _kindColor, 9));
        return hdrRow;
    }
}
