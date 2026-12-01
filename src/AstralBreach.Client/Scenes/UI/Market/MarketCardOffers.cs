using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market's schematic offers in a grid under their heading, with the restock at the heading's end.</summary>
internal sealed class MarketCardOffers
{
    private readonly ArtLibrary _art;
    private readonly Button _reroll;
    private readonly GridContainer _grid;
    private readonly Action<int> _buy;

    /// <summary>Adds the section to the market's <paramref name="body"/>, with no offers yet.</summary>
    public MarketCardOffers(ArtLibrary art, VBoxContainer body, Action reroll, Action<int> buy)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(reroll);
        ArgumentNullException.ThrowIfNull(buy);
        _buy = buy;

        // Section 1: Card Offers + Restock Action
        _reroll = AstralUiKit.CreateSecondaryButton("RESTOCK — 25 ◈", minHeight: 30f, fontSize: 11);
        _reroll.CustomMinimumSize = new Vector2(180f, 30f);
        _reroll.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        _reroll.TooltipText = "Restock Void Market cards, gear, and relics. Cost increases each restock.";
        _reroll.Pressed += reroll;
        body.AddChild(MarketSectionHeader.WithAction("SCHEMATIC OFFERS", _reroll));

        _grid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _grid.AddThemeConstantOverride("h_separation", 12);
        _grid.AddThemeConstantOverride("v_separation", 12);
        body.AddChild(_grid);
    }

    public void Show(MarketRestockModel restock, IReadOnlyList<MarketCardOfferModel> cards)
    {
        ArgumentNullException.ThrowIfNull(restock);
        ArgumentNullException.ThrowIfNull(cards);
        _reroll.Text = restock.Text;
        _reroll.Disabled = !restock.Enabled;

        NodeChildren.Clear(_grid);
        foreach (MarketCardOfferModel offer in cards)
        {
            int offerIndex = offer.OfferIndex;
            _grid.AddChild(MarketCardOfferTile.Build(_art, offer, () => _buy(offerIndex)));
        }
    }
}
