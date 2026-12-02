namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market panel's header.</summary>
/// <param name="Discount">The discount badge, shown while the run's relics discount the market, or null.</param>
/// <param name="Salvage">The Salvage readout, e.g. "80 ◈".</param>
internal sealed record VoidMarketHeaderModel(MarketDiscountModel? Discount, string Salvage);
