using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The slot a card in the hand fills. Every augment card fills one, so an augment that carries none is a fault
/// reported here, where every reader of a card's slot takes it from.
/// </summary>
public static class CardSlot
{
    /// <summary>The slot <paramref name="card"/> fills: its augment's slot, or none for a card that is not an augment.</summary>
    public static ArmamentSlot? Of(CardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Profile.CardType == CardType.Augment ? OfAugment(card) : null;
    }

    /// <summary>The slot the augment card <paramref name="card"/> fills.</summary>
    /// <exception cref="InvalidOperationException">The augment carries no slot, though every augment fills one.</exception>
    public static ArmamentSlot OfAugment(CardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Payload.AugmentSlot
            ?? throw new InvalidOperationException($"The augment card {card.Profile.Name} carries no slot, though every augment fills one.");
    }
}
