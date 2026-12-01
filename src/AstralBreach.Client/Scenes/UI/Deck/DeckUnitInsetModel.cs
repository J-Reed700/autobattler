using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The unit a deck card deploys: its portrait and its stats at the card's upgrade level.</summary>
/// <param name="Unit">The unit, whose portrait the inset shows where the art has one.</param>
/// <param name="Stats">The unit's stats; null when the content has no such unit.</param>
internal sealed record DeckUnitInsetModel(UnitDefId Unit, DeckUnitStatsModel? Stats);
