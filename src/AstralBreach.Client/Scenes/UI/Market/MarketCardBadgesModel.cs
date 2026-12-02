namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The badges along the top of a schematic offer's tile.</summary>
/// <param name="Cost">The Energy cost badge, e.g. "2 ⚡".</param>
/// <param name="CostBelowPrinted">Whether the offer's cost is below the cost the card prints, which colors the badge.</param>
/// <param name="Faction">An exotic schematic's faction badge; null when there is none.</param>
/// <param name="Rarity">The rarity badge, e.g. "RARE"; null for a Starter card, which shows none.</param>
/// <param name="Type">The type badge, e.g. "UNIT".</param>
internal sealed record MarketCardBadgesModel(
    string Cost,
    bool CostBelowPrinted,
    MarketFactionBadgeModel? Faction,
    string? Rarity,
    string Type);
