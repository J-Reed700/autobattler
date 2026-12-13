using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Commands;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Shows the bound battle as it stands: the board, after the events the battle drained since the last refresh, what
/// the player still aims, the top bar, the synergy drawer and the command dock.
/// </summary>
internal sealed class BattleRefresh
{
    private readonly BattleScreenState _state;
    private readonly HexBoard3DView _board;
    private readonly EventPlayback _events;
    private readonly SelectionView _aim;
    private readonly TopBar _topBar;
    private readonly SynergyDock _synergies;
    private readonly CommandDock _commands;

    /// <param name="state">The bound battle and the player's selection.</param>
    /// <param name="board">Shows the battle's units and terrain.</param>
    /// <param name="events">Plays the events the battle drained.</param>
    /// <param name="aim">Shows the player's selection on the hand and the board.</param>
    /// <param name="topBar">Shows the encounter, the telemetry, the resources and the run.</param>
    /// <param name="synergies">Shows the trait synergies on the field.</param>
    /// <param name="commands">Shows the energy, the piles and the commands the battle allows.</param>
    public BattleRefresh(
        BattleScreenState state,
        HexBoard3DView board,
        EventPlayback events,
        SelectionView aim,
        TopBar topBar,
        SynergyDock synergies,
        CommandDock commands)
    {
        _state = state;
        _board = board;
        _events = events;
        _aim = aim;
        _topBar = topBar;
        _synergies = synergies;
        _commands = commands;
    }

    /// <summary>Shows the battle as it stands; nothing happens while no battle is in play.</summary>
    public void Refresh() => Show(_board.BindSession);

    /// <summary>Shows the battle that has just opened: the board rebuilds its actors from scratch. Nothing happens while no battle is in play.</summary>
    public void RefreshAfresh() => Show(_board.BindNewSession);

    private void Show(Action<BattleSession, BattleSnapshot> bind)
    {
        if (_state.Session is not { } session)
        {
            return;
        }

        BattleSnapshot battle = session.GetSnapshot();
        if (battle.Flow.Phase != BattlePhase.ClashPulse && _state.Pace.IsPaused)
        {
            _state.Pace.Resume();
        }

        bool simulationPaused = _state.Pace.IsPaused && battle.Flow.Phase == BattlePhase.ClashPulse;
        _board.SetSimulationPaused(simulationPaused);

        RunSnapshot run = _state.Binding.Run.GetSnapshot();
        IReadOnlyList<IDomainEvent> events = session.DrainVisualEvents();
        bind(session, battle);
        if (events.Count > 0)
        {
            _events.Play(events, battle, run.Commander.Definition);
        }

        _state.Selection.Reconcile(battle);
        _aim.Show(battle.Deck.Hand);
        _topBar.Show(battle, run);
        _topBar.ShowPause(UtilityReadings.Pause(battle.Flow.Phase, simulationPaused));
        _synergies.Show(battle.Battlefield);
        _commands.Show(battle, _state.Selection.CommanderStepMode);
    }

    /// <summary>Drops what the player aims, and shows the battle without it.</summary>
    public void ClearSelection()
    {
        _state.Selection.Clear();
        Refresh();
    }
}
