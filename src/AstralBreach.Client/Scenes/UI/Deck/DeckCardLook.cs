using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>What colors a deck card's tile.</summary>
/// <param name="Type">The card's type, which colors its strip, type badge and banner.</param>
/// <param name="Rarity">The card's rarity, which colors its rarity badge.</param>
/// <param name="IsHero">Whether the card is a hero's, which lights its strip and name in brass.</param>
internal sealed record DeckCardLook(CardType Type, CardRarity Rarity, bool IsHero);
