using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Edits to a forge test's deck that change one card at a time, by its place in the deck.</summary>
internal static class ForgeCampDecks
{
    private const int StarterDeckSize = 12;

    /// <summary>The deck as a run starts it: [0..3 Units, 4..7 Orders, 8..11 Banners], without the cards the run has gained since.</summary>
    public static RunDeck StarterCardsOnly(this RunDeck deck) => deck with { Cards = [.. deck.Cards.Take(StarterDeckSize)] };

    public static RunDeck WithUpgradedCard(this RunDeck deck, int place) =>
        deck.Replacing(deck.Cards[place] with { UpgradeLevel = CardUpgradeLevel.Upgraded });

    public static RunDeck WithStartingTier(this RunDeck deck, int tier, params int[] places)
    {
        foreach (int place in places)
        {
            deck = deck.Replacing(deck.Cards[place] with { StartingTier = tier });
        }

        return deck;
    }

    public static RunDeck WithGearOnCard(this RunDeck deck, int place) =>
        deck.Replacing(deck.Cards[place] with { EquippedItemIds = [ForgeCampFixture.GearItemId] });
}
