using AstralBreach.Domain.Deck;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// What the player's Stars pay for, decided once for card play, the aggregate's spending and the battle snapshot.
/// A card's star cost below zero asks for none.
/// </summary>
public static class StarAffordability
{
    /// <summary>Whether <paramref name="stars"/> pays <paramref name="starCost"/>.</summary>
    public static bool Covers(int stars, int starCost) => starCost <= stars;

    /// <summary>The Stars playing <paramref name="card"/> spends.</summary>
    public static int CostToPlay(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return Math.Max(0, card.Definition.StarCost);
    }

    /// <summary>Whether <paramref name="stars"/> pays for playing <paramref name="card"/>.</summary>
    public static bool CanPayFor(int stars, CardInstance card) => Covers(stars, CostToPlay(card));
}
