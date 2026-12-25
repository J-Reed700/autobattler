using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run's deck and the run-card ID the next card to join it takes. IDs count up from
/// <see cref="RunCardId.First"/> and are never given back, so each card in a run keeps an ID of its own.
/// </summary>
public sealed record RunDeck(ImmutableArray<RunCardEntry> Cards, RunCardId NextRunCardId)
{
    /// <summary>The run never removes a card from a deck this small.</summary>
    public const int MinimumSize = 4;

    /// <summary>A new run's deck: the commander's starter cards, unupgraded, in their listed order.</summary>
    public static RunDeck Starting(IEnumerable<CardDefId> starterCardIds)
    {
        var deck = new RunDeck([], RunCardId.First);
        foreach (CardDefId cardId in starterCardIds)
        {
            deck = deck.Joining(cardId, upgradeLevel: 0);
        }

        return deck;
    }

    public bool CanLoseCard => Cards.Length > MinimumSize;

    public bool HasUpgradableCard => Cards.Any(static card => card.CanBeUpgraded);

    public RunCardEntry? Find(RunCardId runCardId) => Cards.FirstOrDefault(card => card.RunCardId == runCardId);

    public RunDeck Joining(CardDefId cardId, int upgradeLevel) => Adding(RunCardEntry.Joining(NextRunCardId, cardId, upgradeLevel));

    public RunDeck JoiningAtTier(CardDefId cardId, int upgradeLevel, int startingTier) =>
        Adding(RunCardEntry.JoiningAtTier(NextRunCardId, cardId, upgradeLevel, startingTier));

    /// <summary>A copy of <paramref name="source"/> joins: the same card, upgrade, starting tier and enchantment, but none of its items.</summary>
    public RunDeck Replicating(RunCardEntry source) =>
        Adding(new RunCardEntry(NextRunCardId, source.CardDefId, source.UpgradeLevel, source.StartingTier, source.EnchantmentId, EquippedItemIds: []));

    /// <summary>The card with <paramref name="changed"/>'s run-card ID becomes <paramref name="changed"/>.</summary>
    public RunDeck Replacing(RunCardEntry changed) =>
        this with { Cards = Cards.Replace(Cards.First(card => card.RunCardId == changed.RunCardId), changed) };

    /// <summary>Removes the card with <paramref name="card"/>'s run-card ID from the deck.</summary>
    /// <exception cref="KeyNotFoundException">No card in the deck has <paramref name="card"/>'s run-card ID.</exception>
    public RunDeck Removing(RunCardEntry card)
    {
        ArgumentNullException.ThrowIfNull(card);
        for (int i = 0; i < Cards.Length; i++)
        {
            if (Cards[i].RunCardId == card.RunCardId)
            {
                return this with { Cards = Cards.RemoveAt(i) };
            }
        }

        throw new KeyNotFoundException($"Run card {card.RunCardId} is not in this deck.");
    }

    /// <summary>One card that can still be upgraded, drawn at random, takes its upgrade; none when every card has it.</summary>
    public RunDeck UpgradingRandomCard(DeterministicRng rng)
    {
        ImmutableArray<RunCardEntry> upgradable = [.. Cards.Where(static card => card.CanBeUpgraded)];
        if (upgradable.IsEmpty)
        {
            return this;
        }

        RunCardEntry chosen = upgradable[rng.NextInt(upgradable.Length)];
        return Replacing(chosen with { UpgradeLevel = CardUpgradeLevel.Upgraded });
    }

    private RunDeck Adding(RunCardEntry card) => new(Cards.Add(card), NextRunCardId.Next());
}
