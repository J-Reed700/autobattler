using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The unit a deck card deploys: its portrait (at its permanent starting stage) and its stats.</summary>
/// <param name="Unit">The unit, whose portrait the inset shows where the art has one.</param>
/// <param name="Stage">The permanent promotion stage the card deploys at.</param>
/// <param name="Stats">The unit's stats.</param>
internal sealed record DeckUnitInsetModel(UnitDefId Unit, PromotionStage Stage, DeckUnitStatsModel Stats);
