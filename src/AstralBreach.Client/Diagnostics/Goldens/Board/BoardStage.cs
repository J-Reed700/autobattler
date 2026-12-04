using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The board under test, the battle it shows and the selection BattleScreen keeps beside it, with the calls BattleScreen
/// makes on the board, so the scenario drives the board the way the game does.
/// </summary>
internal sealed class BoardStage
{
    // Where a selected hand card sits on screen, for the targeting arc drawn from it.
    private static readonly Vector2 HandCardOrigin = new(640.0f, 860.0f);

    public BoardStage(HexBoard3DView board, BoardOverlays overlays, IContentCatalog catalog, BattleSession session)
    {
        Board = board;
        Overlays = overlays;
        Catalog = catalog;
        Session = session;
        Pointer = new BoardPointer(board);
        board.HexHovered += hex => HoveredHex = hex;
    }

    public HexBoard3DView Board { get; }

    /// <summary>Builds any further board the scenario adds, with its overlay recorded like the first's.</summary>
    public BoardOverlays Overlays { get; }

    public IContentCatalog Catalog { get; }

    public BattleSession Session { get; }

    public BoardPointer Pointer { get; }

    public BattleSnapshot Snapshot => Session.GetSnapshot();

    public CardSnapshot? SelectedCard { get; private set; }

    public bool CommanderStepMode { get; private set; }

    public UnitId? PickedUpUnitId { get; private set; }

    /// <summary>The hex the board last said the pointer is over, as BattleScreen hears it.</summary>
    public HexCoord? HoveredHex { get; private set; }

    /// <summary>
    /// What BattleScreen's refresh does to the board: bind the latest snapshot, show the events since the last, drop a
    /// selection the battle has made stale, then set the interaction state.
    /// </summary>
    public void Refresh() => Show(Board.BindSession);

    /// <summary>What the refresh that starts a battle does to the board: the same, with the actors rebuilt from scratch.</summary>
    public void RefreshAfresh() => Show(Board.BindNewSession);

    private void Show(Action<BattleSession, BattleSnapshot> bind)
    {
        BattleSnapshot snapshot = Session.GetSnapshot();
        IReadOnlyList<IDomainEvent> events = Session.DrainVisualEvents();
        bind(Session, snapshot);
        if (events.Count > 0)
        {
            Board.ProcessVisualEvents(events);
        }

        DropStaleSelection(snapshot);
        ApplyInteraction();
    }

    /// <summary>Drops the events the battle raised so far unseen, as BattleScreen does with the setup's before its first refresh.</summary>
    public void DiscardPendingEvents() => _ = Session.DrainVisualEvents();

    /// <summary>Binds a snapshot the scenario made, the way a refresh with no events binds a real one.</summary>
    public void Bind(BattleSnapshot snapshot)
    {
        Board.BindSession(Session, snapshot);
        ApplyInteraction();
    }

    /// <summary>Binds a snapshot the scenario made with a reset, the way the refresh that starts a battle binds a real one.</summary>
    public void BindAfresh(BattleSnapshot snapshot)
    {
        Board.BindNewSession(Session, snapshot);
        ApplyInteraction();
    }

    /// <summary>Binds a snapshot the scenario made and shows events it made, the way a refresh shows real ones.</summary>
    public void Show(BattleSnapshot snapshot, IReadOnlyList<IDomainEvent> events)
    {
        ArgumentOutOfRangeException.ThrowIfZero(events.Count);
        Board.BindSession(Session, snapshot);
        Board.ProcessVisualEvents(events);
        ApplyInteraction();
    }

    /// <summary>Selects a hand card, or a card the scenario made, as clicking it in the hand does.</summary>
    public void Select(CardSnapshot? card)
    {
        SelectedCard = card;
        CommanderStepMode = false;
        PickedUpUnitId = null;
        ApplyInteraction();
    }

    /// <summary>Picks up a unit, as BattleScreen does when a quick click on a placed unit reaches it.</summary>
    public void PickUp(UnitId unitId)
    {
        PickedUpUnitId = unitId;
        ApplyInteraction();
    }

    /// <summary>Notes the board's own pickup change, which BattleScreen only records.</summary>
    public void NotePickup(UnitId? unitId) => PickedUpUnitId = unitId;

    /// <summary>Turns commander step mode on or off, as clicking the commander does.</summary>
    public void ToggleCommanderStep()
    {
        SelectedCard = null;
        PickedUpUnitId = null;
        CommanderStepMode = !CommanderStepMode;
        Refresh();
    }

    /// <summary>Clears every selection, as Escape or an unchanged placement does.</summary>
    public void ClearSelection()
    {
        SelectedCard = null;
        CommanderStepMode = false;
        PickedUpUnitId = null;
        Refresh();
    }

    /// <summary>Runs a command the way BattleScreen does after a board event asks for it: execute, then refresh.</summary>
    /// <exception cref="InvalidOperationException">The session refused it, so the scenario lost its way.</exception>
    public void Execute(Func<BattleSession, CommandResult> command)
    {
        Run(command);
        SelectedCard = null;
        CommanderStepMode = false;
        PickedUpUnitId = null;
        Refresh();
    }

    /// <summary>Starts a clash pulse the way BattleScreen's pulse button does.</summary>
    public void StartPulse() => Execute(session => session.Execute(new StartClashPulseCommand()));

    /// <summary>Runs <paramref name="ticks"/> ticks of a clash pulse the way a frame of BattleScreen does: execute, then refresh.</summary>
    public void AdvanceTicks(int ticks)
    {
        Run(session => session.Execute(new AdvanceTicksCommand(ticks)));
        Refresh();
    }

    /// <summary>Runs a command the session must refuse, then drops the pickup and refreshes, as BattleScreen does after a refused drop.</summary>
    /// <exception cref="InvalidOperationException">The session accepted it.</exception>
    public void ExecuteRefused(Func<BattleSession, CommandResult> command)
    {
        if (command(Session).Succeeded)
        {
            throw new InvalidOperationException("The scenario expected the session to refuse its command.");
        }

        PickedUpUnitId = null;
        Refresh();
    }

    private void Run(Func<BattleSession, CommandResult> command)
    {
        CommandResult result = command(Session);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The scenario's command was refused: {result.Error}.");
        }
    }

    private void DropStaleSelection(BattleSnapshot snapshot)
    {
        if (SelectedCard is not null && !snapshot.Deck.Hand.Any(c => c.InstanceId == SelectedCard.InstanceId))
        {
            SelectedCard = null;
        }

        if (!snapshot.Commander.StepAvailable)
        {
            CommanderStepMode = false;
        }

        if (PickedUpUnitId is { } picked && !snapshot.Battlefield.Units.Any(u => u.Id == picked && u.Condition.CanReposition))
        {
            PickedUpUnitId = null;
        }
    }

    private void ApplyInteraction() =>
        Board.SetInteractionState(SelectedCard, CommanderStepMode, SelectedCard is null ? null : HandCardOrigin, PickedUpUnitId);
}
