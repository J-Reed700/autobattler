namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>An exotic schematic's faction badge.</summary>
/// <param name="Text">The badge's label, e.g. "AEGIS".</param>
/// <param name="FactionTag">The card's faction tag, which colors the badge and names the faction in its tooltip.</param>
internal sealed record MarketFactionBadgeModel(string Text, string FactionTag);
