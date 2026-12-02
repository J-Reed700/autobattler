using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market panel's header.</summary>
/// <param name="Discount">The discount badge, shown while the run's relics discount the market, or null.</param>
/// <param name="Readout">The commander's hull and the Salvage.</param>
internal sealed record VoidMarketHeaderModel(MarketDiscountModel? Discount, HullSalvageModel Readout);
