using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

/// <summary>What the deck holds, for everything that only reads it; the battle alone deals, plays and discards.</summary>
public interface IDeckView
{
    IReadOnlyList<CardInstance> DrawPile { get; }
    IReadOnlyList<CardInstance> Hand { get; }
    IReadOnlyList<CardInstance> DiscardPile { get; }
    IReadOnlyList<CardInstance> DeployedPile { get; }
    IReadOnlyList<CardInstance> ExhaustedPile { get; }
    IReadOnlyList<CardInstance> FracturedPile { get; }

    /// <summary>The card in the hand with <paramref name="id"/>; null when the hand holds none.</summary>
    CardInstance? FindInHand(CardInstanceId id);
}
