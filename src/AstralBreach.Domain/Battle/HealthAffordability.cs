using AstralBreach.Domain.Deck;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Whether the commander's health pays for a card's health cost, decided once for card play and the battle snapshot.
/// The commander must survive paying it, so the cost has to stay below the health.
/// </summary>
public static class HealthAffordability
{
    /// <summary>Whether a commander with <paramref name="commanderHp"/> health survives paying for <paramref name="card"/>.</summary>
    public static bool CanPayFor(int commanderHp, CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.Play.CommanderHealthCost() < commanderHp;
    }
}
