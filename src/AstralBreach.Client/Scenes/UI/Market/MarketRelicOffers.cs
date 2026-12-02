using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market's relic offers in a row under their heading, beside the Chassis Purge.</summary>
internal sealed class MarketRelicOffers
{
    private readonly MarketEmblemOfferTile _tile;
    private readonly HBoxContainer _row;
    private readonly Action<int> _buy;

    /// <summary>Adds the section to the <paramref name="bottomRow"/> it shares with the purge, with no offers yet.</summary>
    public MarketRelicOffers(ArtLibrary art, HBoxContainer bottomRow, Action<int> buy)
    {
        ArgumentNullException.ThrowIfNull(bottomRow);
        ArgumentNullException.ThrowIfNull(buy);
        _buy = buy;
        _tile = new MarketEmblemOfferTile(art, "RELIC", AstralPalette.AccentBrass, CardArtResolver.ResolveRelicKey);

        var relicsCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        relicsCol.AddThemeConstantOverride("separation", 8);
        bottomRow.AddChild(relicsCol);

        relicsCol.AddChild(MarketSectionHeader.Create("ASTRAL RELICS"));

        _row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _row.AddThemeConstantOverride("separation", 12);
        relicsCol.AddChild(_row);
    }

    public void Show(IReadOnlyList<MarketRelicOfferModel> relics)
    {
        ArgumentNullException.ThrowIfNull(relics);
        NodeChildren.Clear(_row);
        foreach (MarketRelicOfferModel offer in relics)
        {
            int offerIndex = offer.OfferIndex;
            _row.AddChild(_tile.Build(offer.Face, RelicRarityColor.For(offer.Rarity), offer.Price, () => _buy(offerIndex)));
        }
    }
}
