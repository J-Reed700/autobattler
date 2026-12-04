using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A deck card's art: a banner for a card that deploys no unit, or the unit it deploys, framed with the unit's stats.
/// Exactly one of the two is set.
/// </summary>
/// <param name="Banner">What the banner's art is resolved from; null for a card that deploys a unit.</param>
/// <param name="Unit">The unit the card deploys; null for a card that deploys none.</param>
internal sealed record DeckCardArtModel(CardArtSubject? Banner, DeckUnitInsetModel? Unit);
