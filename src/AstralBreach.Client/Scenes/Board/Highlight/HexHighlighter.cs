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

        return ForCard(_rules, _selectedCard, _snapshot.Battlefield.UnitAt(hex), hex);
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

    private static HexHighlightKind ForCard(IBoardRules rules, CardSnapshot card, UnitSnapshot? occupant, HexCoord hex) =>
        card.Profile.TargetRule switch
        {
            CardTargetRule.DeployOrPromoteHex => ForDeployOrPromote(rules, card, occupant, hex),
            CardTargetRule.EmptyDeployHex => ValidWhen(rules.IsValidPlayerDeployHex(hex)),
            CardTargetRule.AnyAlly => ValidWhen(occupant is not null && occupant.Faction == Faction.Player),
            CardTargetRule.AnyEnemy => ValidWhen(occupant is not null && occupant.Faction == Faction.Enemy),
            CardTargetRule.AnyUnit => ValidWhen(occupant is not null),
            CardTargetRule.AnyHex => HexHighlightKind.ValidTarget,
            CardTargetRule.None => HexHighlightKind.ValidTarget,
            CardTargetRule.OpenHexForCommander => ValidWhen(occupant is null),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.TargetRule, "The card targets by a rule the board doesn't know.")
        };

    // Deploying onto a copy of the same unit promotes it instead.
    private static HexHighlightKind ForDeployOrPromote(IBoardRules rules, CardSnapshot card, UnitSnapshot? occupant, HexCoord hex) =>
        occupant is not null && occupant.Faction == Faction.Player && occupant.Profile.DefId == card.Payload.DeployUnitDefId
            ? HexHighlightKind.Promote
            : ValidWhen(rules.IsValidPlayerDeployHex(hex));

    private static HexHighlightKind ValidWhen(bool valid) => valid ? HexHighlightKind.ValidTarget : HexHighlightKind.None;
}
