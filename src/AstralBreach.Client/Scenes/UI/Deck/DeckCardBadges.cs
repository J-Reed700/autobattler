namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The readouts along the top of a deck card's tile.</summary>
/// <param name="Cost">The card's Energy cost, e.g. "2 EN".</param>
/// <param name="Type">The card's type badge, e.g. "UNIT".</param>
/// <param name="Rarity">The card's rarity badge; null for a Starter card.</param>
/// <param name="Upgrade">The card's upgrade level, e.g. "+1"; null for a card not upgraded.</param>
internal sealed record DeckCardBadges(string Cost, string Type, string? Rarity, string? Upgrade);
