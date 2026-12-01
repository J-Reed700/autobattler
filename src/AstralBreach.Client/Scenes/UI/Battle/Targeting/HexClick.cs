using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>
/// What a click on a board hex does, decided from the battle and what the player aims: a picked-up unit goes first,
/// then the commander's step, then the selected card; with nothing aimed, the click picks up the unit on the hex.
/// </summary>
/// <param name="Kind">What the click does.</param>
/// <param name="Unit">The unit it moves: the picked-up unit to reposition, or the unit to pick up; null otherwise.</param>
internal sealed record HexClick(HexClickKind Kind, UnitSnapshot? Unit)
{
    private static readonly HexClick Nothing = new(HexClickKind.Ignored, null);

    /// <summary>What clicking <paramref name="hex"/> does in <paramref name="battle"/>, given what <paramref name="selection"/> aims.</summary>
    public static HexClick For(BattleSnapshot battle, HexCoord hex, BattleSelection selection)
    {
        if (battle.Flow.Outcome != BattleOutcome.InProgress)
        {
            return Nothing;
        }

        if (selection.PickedUpUnitId is { } pickedUpId)
        {
            UnitSnapshot? picked = battle.Battlefield.Units.FirstOrDefault(u => u.Id == pickedUpId);
            return picked is null || picked.Position == hex
                ? new HexClick(HexClickKind.PutBack, null)
                : new HexClick(HexClickKind.Reposition, picked);
        }

        if (selection.CommanderStepMode)
        {
            return new HexClick(HexClickKind.StepCommander, null);
        }

        if (selection.SelectedCard is not null)
        {
            return new HexClick(HexClickKind.PlayCard, null);
        }

        return ForUnitOn(battle, hex);
    }

    private static HexClick ForUnitOn(BattleSnapshot battle, HexCoord hex)
    {
        UnitSnapshot? clicked = battle.Battlefield.Units.FirstOrDefault(u => u.Position == hex);
        if (clicked is not null && clicked.Condition.CanReposition)
        {
            return new HexClick(HexClickKind.PickUp, clicked);
        }

        return clicked is not null && clicked.Profile.UnitClass == UnitClass.Commander && battle.Commander.StepAvailable
            ? new HexClick(HexClickKind.ToggleStep, null)
            : Nothing;
    }
}
