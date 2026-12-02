using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>
/// What the player is doing on the board: what is selected, and what the pointer is doing. It keeps the two in step:
/// a drag picks up the unit pressed on, and a selection with nothing picked up drops any press in progress.
/// </summary>
internal sealed class BoardInteraction
{
    public BoardSelection Selection { get; } = new();

    public PointerGesture Gesture { get; } = new();

    /// <summary>Takes the battle screen's selection. A selection with nothing picked up drops any press in progress.</summary>
    public void Select(CardSnapshot? selectedCard, bool commanderStepMode, Vector2? cardOriginGlobal, UnitId? pickedUpUnitId)
    {
        Selection.Select(selectedCard, commanderStepMode, cardOriginGlobal, pickedUpUnitId);
        if (!pickedUpUnitId.HasValue)
        {
            Gesture.DisarmDrag();
        }
    }

    /// <summary>Turns the press into a drag, which picks up the unit pressed on.</summary>
    /// <exception cref="InvalidOperationException">No press landed on a unit.</exception>
    public void StartDragging()
    {
        UnitId unit = Gesture.DragCandidate ?? throw new InvalidOperationException("A drag starts only from a press on a unit.");
        Gesture.StartDragging();
        Selection.PickUp(unit);
    }

    /// <summary>Puts the picked-up unit back down and drops any press in progress.</summary>
    public void CancelPickup()
    {
        Selection.DropPickup();
        Gesture.DisarmDrag();
    }
}
