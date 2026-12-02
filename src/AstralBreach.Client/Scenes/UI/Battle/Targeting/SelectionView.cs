using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// Shows what the player aims: the selected card raised in the hand, and on the board the card's targets, the
/// commander's step or the moves of the picked-up unit.
/// </summary>
internal sealed class SelectionView
{
    private readonly BattleSelection _selection;
    private readonly CardHandView _hand;
    private readonly HexBoard3DView _board;

    public SelectionView(BattleSelection selection, CardHandView hand, HexBoard3DView board)
    {
        _selection = selection;
        _hand = hand;
        _board = board;
    }

    /// <summary>Deals <paramref name="hand"/> with the selected card raised, then shows the aim on the board.</summary>
    public void Show(IReadOnlyList<CardSnapshot> hand)
    {
        _hand.SetHand(hand, _selection.SelectedCard?.InstanceId);
        ShowOnBoard();
    }

    /// <summary>Shows the aim on the board, from the selected card's place in the hand.</summary>
    public void ShowOnBoard() => _board.SetInteractionState(
        _selection.SelectedCard,
        _selection.CommanderStepMode,
        _hand.GetSelectedCardScreenOrigin(),
        _selection.PickedUpUnitId);
}
