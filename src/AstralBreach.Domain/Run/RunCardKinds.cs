using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Which kinds of card a run lets carry gear, and which it offers as spoils. <see cref="RunAggregate"/> refuses or
/// skips every other card, and a saved run is checked against the same answers.
/// </summary>
internal static class RunCardKinds
{
    /// <summary>Only Unit and Banner cards carry items.</summary>
    public static bool CanCarryItems(CardDefinition card) => card.CardType is CardType.Unit or CardType.Banner;

    /// <summary>Only Unit and Banner cards take a forge enchantment.</summary>
    public static bool CanTakeEnchantment(CardDefinition card) => card.CardType is CardType.Unit or CardType.Banner;

    /// <summary>
    /// Battle spoils and armory requisitions offer cards from beyond the starter decks; the picker only falls back on
    /// starter cards when <see cref="ContentOffersSpoils"/> is false.
    /// </summary>
    public static bool IsOfferedAsSpoil(CardDefinition card) => card.Rarity != CardRarity.Starter;

    /// <summary>
    /// Whether any of <paramref name="cards"/> is offered as a spoil. When none is, the spoils picker offers starter
    /// cards instead, so a saved offer of starter cards is only reachable then.
    /// </summary>
    public static bool ContentOffersSpoils(IEnumerable<CardDefinition> cards) => cards.Any(IsOfferedAsSpoil);
}
