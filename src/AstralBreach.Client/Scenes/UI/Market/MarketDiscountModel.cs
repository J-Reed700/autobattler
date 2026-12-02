namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The discount badge in the market's header, naming the discount the run's relics give together.</summary>
/// <param name="Badge">The badge's label, e.g. "DISCOUNT -25%".</param>
/// <param name="Tooltip">The badge's tooltip, saying what the discount takes off.</param>
internal sealed record MarketDiscountModel(string Badge, string Tooltip);
