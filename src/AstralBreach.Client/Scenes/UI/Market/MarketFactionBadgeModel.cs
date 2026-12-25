using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>An exotic schematic's faction badge.</summary>
/// <param name="Text">The badge's label, the faction's full name, e.g. "AEGIS DIRECTORATE".</param>
/// <param name="FactionTag">The card's faction tag, which colors the badge.</param>
internal sealed record MarketFactionBadgeModel(string Text, FactionTag FactionTag);
