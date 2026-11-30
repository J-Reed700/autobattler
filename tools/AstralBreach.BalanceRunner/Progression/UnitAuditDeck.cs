using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>The deck the unit suite plays a card in: the commander's deck, copies of the card, and random draws from what the commander can draft.</summary>
internal static class UnitAuditDeck
{
    private const int CopiesOfTarget = 2;
    private const int RandomDraws = 2;

    /// <summary>
    /// <paramref name="baseDeck"/> plus the card under test and extra cards drawn from <paramref name="draftPool"/> with
    /// <paramref name="rng"/>. The pool is never empty: <see cref="DraftPools.CardsFor"/> rejects a commander without one.
    /// </summary>
    public static List<BattleDeckCard> Build(
        IReadOnlyList<BattleDeckCard> baseDeck,
        CardDefId targetCardId,
        ImmutableArray<CardDefId> draftPool,
        DeterministicRng rng)
    {
        List<BattleDeckCard> deck = new(baseDeck.Count + CopiesOfTarget + RandomDraws);
        deck.AddRange(baseDeck);

        for (int i = 0; i < CopiesOfTarget; i++)
        {
            deck.Add(BattleDeckCard.Unmodified(targetCardId));
        }

        for (int i = 0; i < RandomDraws; i++)
        {
            deck.Add(BattleDeckCard.Unmodified(draftPool[rng.NextInt(draftPool.Length)]));
        }

        return deck;
    }
}
