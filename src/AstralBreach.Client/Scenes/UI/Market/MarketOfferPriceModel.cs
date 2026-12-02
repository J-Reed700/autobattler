namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>An offer's footer: its price and its button, styled by whether it can be bought.</summary>
/// <param name="State">Whether the offer can be bought.</param>
/// <param name="Price">The price, e.g. "40 ◈", or "SOLD".</param>
/// <param name="Button">The button's label, e.g. "ACQUIRE".</param>
internal sealed record MarketOfferPriceModel(MarketOfferState State, string Price, string Button);
