using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market's gear offers in a row under their heading, or a line saying there are none.</summary>
internal sealed class MarketGearOffers
{
    private readonly MarketEmblemOfferTile _tile;
    private readonly HBoxContainer _row;
    private readonly Action<int> _buy;

    /// <summary>Adds the section to the market's <paramref name="body"/>, with no offers yet.</summary>
    public MarketGearOffers(ArtLibrary art, VBoxContainer body, Action<int> buy)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(buy);
        _buy = buy;
        _tile = new MarketEmblemOfferTile(art, "GEAR", AstralPalette.TextSecondary, CardArtResolver.ResolveGearKey);

        // Section 2: Cybernetic Gear Offers
        body.AddChild(MarketSectionHeader.Create("CYBERNETIC GEAR"));

        _row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _row.AddThemeConstantOverride("separation", 12);
        body.AddChild(_row);
    }

    public void Show(IReadOnlyList<MarketGearOfferModel> gear)
    {
        ArgumentNullException.ThrowIfNull(gear);
        NodeChildren.Clear(_row);
        if (gear.Count == 0)
        {
            var noGearLbl = new Label { Text = "No cybernetic gear available at this Void Market." };
            AstralUiKit.StyleBodyLabel(noGearLbl, 12, AstralPalette.TextMuted);
            _row.AddChild(noGearLbl);
            return;
        }

        foreach (MarketGearOfferModel offer in gear)
        {
            int offerIndex = offer.OfferIndex;
            _row.AddChild(_tile.Build(offer.Face, AstralUiKit.ForItemRarity(offer.Rarity), offer.Price, () => _buy(offerIndex)));
        }
    }
}
