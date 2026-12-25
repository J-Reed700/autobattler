using AstralBreach.Domain.Deck;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// What the player's Embers pay for, decided once for card play, the aggregate's spending and the battle snapshot.
/// Content validation rejects a negative Ember cost, so a card spends the Embers it prints.
/// </summary>
public static class EmberAffordability
{
    /// <summary>Whether <paramref name="embers"/> pays <paramref name="emberCost"/>.</summary>
    public static bool Covers(int embers, int emberCost) => emberCost <= embers;

    /// <summary>The Embers playing <paramref name="card"/> spends.</summary>
    public static int CostToPlay(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.Cost.Ember;
    }

    /// <summary>Whether <paramref name="embers"/> pays for playing <paramref name="card"/>.</summary>
    public static bool CanPayFor(int embers, CardInstance card) => Covers(embers, CostToPlay(card));
}
