using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Thin Application Facade wrapping BattleAggregate and IBattleModeController for UI clients and integration tests.
/// </summary>
public sealed class BattleSession
{
    private readonly BattleAggregate _battle;
    private readonly IBattleModeController _modeController;
    private readonly BattleSnapshotBuilder _snapshotBuilder;
    private readonly BattlePreviewer _previewer;
    private readonly BattleEventRecorder _eventRecorder;

    // Sessions are assembled by BattleFactory only: it wires the aggregate, the mode controller and the
    // policies they share, so every collaborator is required and none is defaulted here.
    internal BattleSession(
        BattleAggregate battle,
        IBattleModeController modeController,
        BattleSnapshotBuilder snapshotBuilder,
        BattlePreviewer previewer,
        BattleEventRecorder eventRecorder)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        _modeController = modeController ?? throw new ArgumentNullException(nameof(modeController));
        _snapshotBuilder = snapshotBuilder ?? throw new ArgumentNullException(nameof(snapshotBuilder));
        _previewer = previewer ?? throw new ArgumentNullException(nameof(previewer));
        _eventRecorder = eventRecorder ?? throw new ArgumentNullException(nameof(eventRecorder));
        Board = BattleBoardSnapshot.Of(battle.Grid);
        _modeController.Initialize(_battle);
    }

    /// <summary>The board this battle is fought on.</summary>
    public BattleBoardSnapshot Board { get; }

    public CommandResult Execute(PlayCardCommand command)
    {
        return CommandResult.From(_modeController.PlayCard(_battle, command.CardId, command.TargetHex));
    }

    public CommandResult Execute(MoveCommanderCommand command)
    {
        bool moved = _modeController.TryMoveCommander(_battle, command.TargetHex);
        return moved
            ? CommandResult.Ok(_battle.PlayerCommanderId)
            : CommandResult.Fail(BattleCommandError.CommanderStepNotAllowed);
    }

    public CommandResult Execute(RepositionUnitCommand command)
    {
        bool moved = _modeController.TryRepositionUnit(_battle, command.UnitId, command.TargetHex);
        return moved
            ? CommandResult.Ok(command.UnitId)
            : CommandResult.Fail(BattleCommandError.RepositionNotAllowed);
    }

    public CommandResult Execute(StartClashPulseCommand _)
    {
        bool started = _modeController.StartClashPulse(_battle);
        return started
            ? CommandResult.Ok()
            : CommandResult.Fail(BattleCommandError.ClashPulseNotAllowed);
    }

    public CommandResult Execute(AdvanceTicksCommand command)
    {
        if (command.TickCount < 0)
        {
            return CommandResult.Fail(BattleCommandError.NegativeTickCount);
        }

        _modeController.AdvanceTicks(_battle, command.TickCount);
        return CommandResult.Ok();
    }

    /// <summary>
    /// Whether <paramref name="hex"/> is open and in the player's deployment zone: their starting zone, or a hex
    /// next to their commander or one of their banners.
    /// </summary>
    public bool IsValidPlayerDeployHex(HexCoord hex) => _battle.IsValidPlayerDeployHex(hex);

    /// <summary>
    /// Whether a <see cref="PlayCardCommand"/> for a card aimed as <paramref name="card"/> may target
    /// <paramref name="hex"/> now: the refusal the play would give there, by the same rule the play checks. A play is
    /// still refused when the battle has ended, outside the phase its mode plays cards in, or when the card's Energy,
    /// Stars or health cost can't be paid; this answers for the target only.
    /// </summary>
    public CardTargetSnapshot JudgeCardTarget(CardTargeting card, HexCoord hex)
    {
        CardTargetVerdict verdict = CardTargetJudge.Judge(_battle, card, hex);
        return verdict.IsAllowed ? CardTargetSnapshot.Allowed(verdict.Promotes) : CardTargetSnapshot.Refused(verdict.Refusal);
    }

    /// <summary>
    /// Pure read-only tactical lookahead for playing <paramref name="cardId"/> on <paramref name="hex"/>: projected
    /// attack reach, opening blink landing, first target sightline, redirected enemy intents, Bulwark Commander guard
    /// link, and synergy tier breakthroughs. Returns null if the card is not in hand, does not deploy a unit, or
    /// <paramref name="hex"/> is refused.
    /// </summary>
    public CardPlayPreviewSnapshot? PreviewCardPlay(CardInstanceId cardId, HexCoord hex) =>
        _previewer.PreviewCardPlay(cardId, hex);

    /// <summary>Whether a <see cref="RepositionUnitCommand"/> would move or swap the unit onto <paramref name="hex"/> now.</summary>
    public bool IsValidRepositionDestination(UnitId unitId, HexCoord hex) => _modeController.CanRepositionUnitTo(_battle, unitId, hex);

    /// <summary>Whether a <see cref="MoveCommanderCommand"/> would step the commander onto <paramref name="hex"/> now.</summary>
    public bool CanMoveCommanderTo(HexCoord hex) => _modeController.CanMoveCommanderTo(_battle, hex);

    public IReadOnlyList<IDomainEvent> DrainVisualEvents() => _eventRecorder.Drain();

    public ulong ComputeStateHash() => StateHasher.ComputeHash(_battle);

    public BattleSnapshot GetSnapshot() => _snapshotBuilder.Build(_modeController);
}
