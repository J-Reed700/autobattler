namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>What the Void Market shows: its header, the restock, the offers of each kind, and the Chassis Purge.</summary>
/// <param name="Header">The panel's header.</param>
/// <param name="Restock">The restock button.</param>
/// <param name="Cards">The schematics on offer, in the shop's order; none when there is no market.</param>
/// <param name="Gear">The gear modules on offer, in the shop's order; none when there is no market.</param>
/// <param name="Relics">The relics on offer, in the shop's order; none when there is no market.</param>
/// <param name="Purge">The Chassis Purge.</param>
internal sealed record VoidMarketModel(
    VoidMarketHeaderModel Header,
    MarketRestockModel Restock,
    IReadOnlyList<MarketCardOfferModel> Cards,
    IReadOnlyList<MarketGearOfferModel> Gear,
    IReadOnlyList<MarketRelicOfferModel> Relics,
    ChassisPurgeModel Purge);
