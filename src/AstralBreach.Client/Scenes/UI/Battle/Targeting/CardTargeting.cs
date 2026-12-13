using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// Aims and plays the hand's cards: a click selects a card, puts it back down or casts it, a hover shows the card in
/// the inspector, and the selected card is played on the hex it targets.
/// </summary>
internal sealed class CardTargeting
{
    private readonly BattleScreenState _state;
    private readonly SelectionView _aim;
    private readonly UnitInspectorPanel _inspector;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and the player's selection.</param>
    /// <param name="aim">Shows the selection on the hand and the board.</param>
    /// <param name="inspector">Shows the card selected or under the pointer.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle once a card is played.</param>
    public CardTargeting(
        BattleScreenState state,
        SelectionView aim,
        UnitInspectorPanel inspector,
        Action<string> toast,
        BattleRefresh refresh)
    {
        _state = state;
        _aim = aim;
        _inspector = inspector;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>Handles a click on <paramref name="clicked"/> in the hand, as <see cref="CardClick"/> decides it.</summary>
    public void Click(CardSnapshot clicked)
    {
        if (_state.Session is not { } session)
        {
            return;
        }

        BattleSnapshot battle = session.GetSnapshot();
        switch (CardClick.For(battle, clicked, _state.Selection))
        {
            case { Kind: CardClickKind.Refused } refused:
                _toast(refused.Toast);
                break;
            case { Kind: CardClickKind.Cast }:
                Play(null);
                break;
            case { } toggled:
                Toggle(toggled, battle.Deck.Hand);
                break;
        }
    }

    /// <summary>Shows <paramref name="card"/>, now under the pointer, in the inspector; null once the pointer leaves the hand.</summary>
    public void Hover(CardSnapshot? card)
    {
        _state.Selection.Hover(card);
        if (card is not null)
        {
            _state.InspectUnit(null);
            _inspector.ShowCard(card);
        }
    }

    /// <summary>Plays the selected card on <paramref name="hex"/>, or with no target when it targets no hex.</summary>
    public void PlayOn(HexCoord hex)
    {
        if (_state.Selection.SelectedCard is { } card)
        {
            Play(card.Profile.TargetRule == CardTargetRule.None ? null : hex);
        }
    }

    /// <summary>Ensures <paramref name="card"/> remains aimed when a press turns into a drag-to-hex gesture.</summary>
    public void BeginDrag(CardSnapshot card)
    {
        if (_state.Session is not { } session || _state.Selection.IsSelected(card))
        {
            return;
        }

        BattleSnapshot battle = session.GetSnapshot();
        if (CardClick.For(battle, card, _state.Selection) is { Kind: CardClickKind.Selected } selected)
        {
            Toggle(selected, battle.Deck.Hand);
        }
    }

    /// <summary>Resolves a card drag released at <paramref name="droppedHex"/>, playing there or cancelling cleanly.</summary>
    public void EndDrag(CardSnapshot card, HexCoord? droppedHex)
    {
        if (!_state.Selection.IsSelected(card))
        {
            return;
        }

        if (droppedHex is { } hex)
        {
            Play(card.Profile.TargetRule == CardTargetRule.None ? null : hex);
        }
        else
        {
            _refresh.ClearSelection();
        }
    }

    private void Toggle(CardClick click, IReadOnlyList<CardSnapshot> hand)
    {
        _state.Sfx?.PlayCardSelect();
        _state.Selection.ToggleCard(click.Card);
        _aim.Show(hand);
        if (click.Kind == CardClickKind.Selected)
        {
            _state.InspectUnit(null);
            _inspector.ShowCard(click.Card);
            _toast(click.Toast);
        }
    }

    // A refused play leaves the card selected, with the toast saying why.
    private void Play(HexCoord? targetHex)
    {
        if (_state.Session is not { } session || _state.Selection.SelectedCard is not { } card)
        {
            return;
        }

        CommandResult result = _state.Binding.Presenter.PlayCard(card.InstanceId, targetHex);
        if (!result.Succeeded)
        {
            BattleSnapshot current = session.GetSnapshot();
            CardSnapshot fresh = current.Deck.Hand.FirstOrDefault(c => c.InstanceId == card.InstanceId) ?? card;
            _toast(BattleCommandErrorText.ForCardPlay(result.Error, card.InstanceId, targetHex, fresh.Cost, current.Resources));
            return;
        }

        CardPlayFeedback feedback = CardPlayFeedback.For(card, result.WasPromotion);
        if (feedback.Sound is { } sound && _state.Sfx is { } sfx)
        {
            BattleSounds.Play(sfx, sound);
        }

        _toast(feedback.Toast);
        _state.Selection.DeselectCard();
        _refresh.Refresh();
    }
}
