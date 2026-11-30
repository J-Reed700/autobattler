using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>
/// Which hexes the player's current selection lights: where a picked-up unit may move, where the commander may step,
/// or what the selected card may target. Nothing is lit until a battle is bound.
/// </summary>
internal sealed class HexHighlighter
{
    private readonly IBoardRules? _rules;
    private readonly BattleSnapshot? _snapshot;
    private readonly CardSnapshot? _selectedCard;
    private readonly bool _commanderStepMode;
    private readonly UnitId? _pickedUpUnitId;
    private readonly UnitSnapshot? _commander;

    public HexHighlighter(IBoardRules? rules, BattleSnapshot? snapshot, BoardSelection selection)
    {
        ArgumentNullException.ThrowIfNull(selection);
        _rules = rules;
        _snapshot = snapshot;
        _selectedCard = selection.SelectedCard;
        _commanderStepMode = selection.CommanderStepMode;
        _pickedUpUnitId = selection.PickedUpUnitId;
        _commander = snapshot?.Battlefield.Units.FirstOrDefault(u => u.Profile.UnitClass == UnitClass.Commander && u.Faction == Faction.Player);
    }

    public HexHighlightKind Classify(HexCoord hex)
    {
        if (_rules is null || _snapshot is null)
        {
            return HexHighlightKind.None;
        }

        if (_pickedUpUnitId.HasValue)
        {
            return ForPickup(_rules, _snapshot, _pickedUpUnitId.Value, hex);
        }

        if (_commanderStepMode && _commander is not null && _snapshot.Commander.StepAvailable)
        {
            return _rules.CanMoveCommanderTo(hex) ? HexHighlightKind.CommanderStep : HexHighlightKind.None;
        }

        if (_selectedCard is null)
        {
            return HexHighlightKind.None;
        }

        return ForCard(_rules, _selectedCard, hex);
    }

    private static HexHighlightKind ForPickup(IBoardRules rules, BattleSnapshot snapshot, UnitId pickedUp, HexCoord hex)
    {
        if (!rules.IsValidRepositionDestination(pickedUp, hex))
        {
            return HexHighlightKind.None;
        }

        return snapshot.Battlefield.UnitAt(hex) is not null
            ? HexHighlightKind.RepositionSwap
            : HexHighlightKind.Reposition;
    }

    // The battle judges where the card may be played; the board shows a promotion apart from any other target.
    private static HexHighlightKind ForCard(IBoardRules rules, CardSnapshot card, HexCoord hex)
    {
        CardTargetSnapshot target = rules.JudgeCardTarget(card.Profile.Targeting, hex);
        if (!target.IsAllowed)
        {
            return HexHighlightKind.None;
        }

        return target.Promotes ? HexHighlightKind.Promote : HexHighlightKind.ValidTarget;
    }
}
