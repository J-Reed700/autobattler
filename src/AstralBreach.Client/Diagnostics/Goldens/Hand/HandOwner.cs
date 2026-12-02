using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// What BattleScreen does with its hand, played by the scene: it deals each new hand keeping the selected card while
/// the hand still holds it, and answers a click on a card by selecting that card, or by clearing the selection when
/// the card was the selected one. Unlike BattleScreen it never refuses a click, so an unpayable card is selected too.
/// </summary>
internal sealed class HandOwner
{
    private readonly CardHandView _hand;
    private IReadOnlyList<CardSnapshot> _cards = [];
    private CardInstanceId? _selected;

    public HandOwner(CardHandView hand)
    {
        _hand = hand;
        _hand.CardClicked += OnCardClicked;
    }

    /// <summary>The card the owner has selected, held by the hand or not.</summary>
    public CardInstanceId? Selected => _selected;

    /// <summary>Deals <paramref name="cards"/>, keeping the selection only while they hold the selected card.</summary>
    public void Deal(IReadOnlyList<CardSnapshot> cards) =>
        Show(cards, cards.Any(c => c.InstanceId == _selected) ? _selected : null);

    /// <summary>Shows <paramref name="cards"/> with <paramref name="selected"/> as the selected card, held or not.</summary>
    public void Show(IReadOnlyList<CardSnapshot> cards, CardInstanceId? selected)
    {
        _cards = cards;
        _selected = selected;
        _hand.SetHand(cards, selected);
    }

    private void OnCardClicked(CardSnapshot card) => Show(_cards, _selected == card.InstanceId ? null : card.InstanceId);
}
