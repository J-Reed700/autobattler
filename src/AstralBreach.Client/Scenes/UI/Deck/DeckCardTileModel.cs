namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A deck card's tile on the deck tab.</summary>
/// <param name="Look">What colors the tile.</param>
/// <param name="Badges">The tile's top row of readouts.</param>
/// <param name="Art">The card's art: a banner, or the unit it deploys.</param>
/// <param name="Name">The card's name, with its upgrade level.</param>
/// <param name="Description">The card's description, with its glossary terms.</param>
/// <param name="Enchantment">The enchantment the card carries; null when it carries none.</param>
/// <param name="Gear">The card's gear slots; null for a card that can't carry gear.</param>
internal sealed record DeckCardTileModel(
    DeckCardLook Look,
    DeckCardBadges Badges,
    DeckCardArtModel Art,
    string Name,
    string Description,
    DeckEnchantmentModel? Enchantment,
    CardGearModel? Gear);
