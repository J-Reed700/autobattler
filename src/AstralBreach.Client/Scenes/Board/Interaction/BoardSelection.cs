using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>
/// What the player has chosen to act with: the card or commander step the battle screen has selected, where the card
/// was taken from, and the unit picked up to reposition.
/// </summary>
internal sealed class BoardSelection
{
    public CardSnapshot? SelectedCard { get; private set; }

    public bool CommanderStepMode { get; private set; }

    public Vector2? CardOriginGlobal { get; private set; }

    public UnitId? PickedUpUnitId { get; private set; }

    /// <summary>Whether a press on a unit may start a drag: nothing is selected or picked up.</summary>
    public bool IsFreeToDrag => SelectedCard is null && !CommanderStepMode && !PickedUpUnitId.HasValue;

    public void Select(CardSnapshot? selectedCard, bool commanderStepMode, Vector2? cardOriginGlobal, UnitId? pickedUpUnitId)
    {
        SelectedCard = selectedCard;
        CommanderStepMode = commanderStepMode;
        CardOriginGlobal = cardOriginGlobal;
        PickedUpUnitId = pickedUpUnitId;
    }

    public void PickUp(UnitId unit) => PickedUpUnitId = unit;

    public void DropPickup() => PickedUpUnitId = null;
}
