using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// What the player is aiming on the battle screen: the card selected to play, the card hovered, the commander step and
/// the unit picked up to move.
/// </summary>
internal sealed class BattleSelection
{
    public CardSnapshot? SelectedCard { get; private set; }

    public CardSnapshot? HoveredCard { get; private set; }

    public bool CommanderStepMode { get; private set; }

    public UnitId? PickedUpUnitId { get; private set; }

    /// <summary>Whether the player has a card selected or under the pointer, which slows a blitz to bullet time.</summary>
    public bool IsCardFocused => SelectedCard is not null || HoveredCard is not null;

    public bool IsSelected(CardSnapshot card) => SelectedCard?.InstanceId == card.InstanceId;

    /// <summary>Selects <paramref name="card"/>, or deselects it when it is the selected card, and drops the step and any pickup.</summary>
    public void ToggleCard(CardSnapshot card)
    {
        CommanderStepMode = false;
        PickedUpUnitId = null;
        SelectedCard = IsSelected(card) ? null : card;
    }

    public void DeselectCard() => SelectedCard = null;

    public void Hover(CardSnapshot? card) => HoveredCard = card;

    /// <summary>Starts aiming the commander's step, or stops it, and drops the selected card and any pickup.</summary>
    public void ToggleCommanderStep()
    {
        SelectedCard = null;
        PickedUpUnitId = null;
        CommanderStepMode = !CommanderStepMode;
    }

    public void EndCommanderStep() => CommanderStepMode = false;

    /// <summary>Picks up the unit <paramref name="unitId"/> to move, or drops the pickup when it is null.</summary>
    public void PickUp(UnitId? unitId) => PickedUpUnitId = unitId;

    /// <summary>Drops the selected card, the commander step and any picked-up unit. The hovered card stays.</summary>
    public void Clear()
    {
        SelectedCard = null;
        CommanderStepMode = false;
        PickedUpUnitId = null;
    }

    /// <summary>Drops everything, the hovered card too, as a battle starting afresh does.</summary>
    public void Reset()
    {
        Clear();
        HoveredCard = null;
    }

    /// <summary>
    /// Drops what <paramref name="battle"/> no longer allows: a selected or hovered card that left the hand (refreshing
    /// the kept snapshots), a step the commander can't take, and a picked-up unit that died or can't move any more.
    /// </summary>
    public void Reconcile(BattleSnapshot battle)
    {
        if (SelectedCard is { } selected)
        {
            SelectedCard = battle.Deck.Hand.FirstOrDefault(c => c.InstanceId == selected.InstanceId);
        }

        if (HoveredCard is { } hovered)
        {
            HoveredCard = battle.Deck.Hand.FirstOrDefault(c => c.InstanceId == hovered.InstanceId);
        }

        if (!battle.Commander.StepAvailable)
        {
            CommanderStepMode = false;
        }

        if (PickedUpUnitId is { } picked && !battle.Battlefield.Units.Any(u => u.Id == picked && u.Condition.CanReposition))
        {
            PickedUpUnitId = null;
        }
    }
}
