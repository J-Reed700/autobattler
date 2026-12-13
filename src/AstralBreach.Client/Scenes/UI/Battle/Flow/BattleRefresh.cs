using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Shows the bound battle as it stands: the board, after the events the battle drained since the last refresh, what
/// the player still aims, the top bar, the synergy drawer, the command dock, and any unit currently inspected.
/// </summary>
internal sealed class BattleRefresh
{
    private readonly BattleScreenState _state;
    private readonly BattleScene _scene;
    private readonly EventPlayback _events;
    private readonly SelectionView _aim;

    /// <param name="state">The bound battle, the player's selection and the inspected unit.</param>
    /// <param name="scene">The battle screen's views.</param>
    /// <param name="events">Plays the events the battle drained.</param>
    /// <param name="aim">Shows the player's selection on the hand and the board.</param>
    public BattleRefresh(BattleScreenState state, BattleScene scene, EventPlayback events, SelectionView aim)
    {
        _state = state;
        _scene = scene;
        _events = events;
        _aim = aim;
    }

    /// <summary>Shows the battle as it stands; nothing happens while no battle is in play.</summary>
    public void Refresh() => Show(_scene.Board.BindSession);

    /// <summary>Shows the battle that has just opened: the board rebuilds its actors from scratch. Nothing happens while no battle is in play.</summary>
    public void RefreshAfresh() => Show(_scene.Board.BindNewSession);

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
        _scene.Board.SetSimulationPaused(simulationPaused);

        RunSnapshot run = _state.Binding.Run.GetSnapshot();
        IReadOnlyList<IDomainEvent> events = session.DrainVisualEvents();
        bind(session, battle);
        if (events.Count > 0)
        {
            _events.Play(events, battle, run.Commander.Definition);
        }

        _state.Selection.Reconcile(battle);
        _aim.Show(battle.Deck.Hand);
        _scene.TopBar.Show(battle, run);
        _scene.TopBar.ShowPause(UtilityReadings.Pause(battle.Flow.Phase, simulationPaused));
        _scene.Synergies.Show(battle.Battlefield);
        _scene.Commands.Show(battle, _state.Selection.CommanderStepMode);
        RefreshInspector(battle);
    }

    /// <summary>Drops what the player aims, and shows the battle without it.</summary>
    public void ClearSelection()
    {
        _state.Selection.Clear();
        Refresh();
    }

    private void RefreshInspector(BattleSnapshot battle)
    {
        if (_state.InspectedUnitId is not { } inspectedId)
        {
            return;
        }

        UnitSnapshot? unit = battle.Battlefield.Units.FirstOrDefault(u => u.Id == inspectedId);
        if (unit is not null)
        {
            _scene.Inspector.ShowUnit(unit, _state.Binding.Catalog.GetUnit(unit.Profile.DefId));
        }
    }
}
