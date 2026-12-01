using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The foot of an offer's tile: its price, then the button that buys it while it can be bought.</summary>
internal static class MarketOfferFooter
{
    public static HBoxContainer Create(MarketOfferPriceModel price, Action buy)
    {
        ArgumentNullException.ThrowIfNull(price);
        ArgumentNullException.ThrowIfNull(buy);
        var footer = new HBoxContainer();
        footer.AddThemeConstantOverride("separation", 10);

        var priceLbl = new Label
        {
            Text = price.Price,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(priceLbl, 14, PriceColor(price.State), bold: true);
        footer.AddChild(priceLbl);

        bool available = price.State == MarketOfferState.Available;
        Button buyBtn = available
            ? AstralUiKit.CreatePrimaryButton(price.Button, minHeight: 34f, fontSize: 12)
            : AstralUiKit.CreateSecondaryButton(price.Button, minHeight: 34f, fontSize: 11);

        buyBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        buyBtn.Disabled = !available;
        buyBtn.Pressed += buy;
        footer.AddChild(buyBtn);

        return footer;
    }

    private static Color PriceColor(MarketOfferState state) => state switch
    {
        MarketOfferState.Available => AstralPalette.AccentBrass,
        MarketOfferState.OutOfReach => AstralPalette.HpRed,
        MarketOfferState.Sold => AstralPalette.TextDim,
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Not an offer's state."),
    };
}
