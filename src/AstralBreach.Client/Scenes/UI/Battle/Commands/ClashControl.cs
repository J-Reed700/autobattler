using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>
/// Drives clash-pulse playback: starting a clash from START CLASH or Space, toggling mid-clash Tactical Freeze
/// (Space / P / PAUSE), and stepping a single deterministic tick while frozen (.).
/// </summary>
internal sealed class ClashControl
{
    private readonly BattleScreenState _state;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and its presenter, the player's selection, the clash's pace and kill streak.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle once the clash has started or stepped.</param>
    public ClashControl(BattleScreenState state, Action<string> toast, BattleRefresh refresh)
    {
        _state = state;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>
    /// Starts a clash pulse when the battle would start one, as START CLASH shows: once it has started, the aim is
    /// dropped, the clock and kill streak start afresh and the battle is shown. Otherwise nothing changes, and a
    /// refusal from the battle is reported.
    /// </summary>
    public void StartClash()
    {
        if (_state.Session is not { } session || !session.GetSnapshot().Flow.Pulse.CanStart)
        {
            return;
        }

        if (_state.Binding.Presenter.StartClash(session))
        {
            _state.Selection.Clear();
            _state.Pace.RestartClock();
            _state.RestartStreak();
            _state.Sfx?.PlayAbilityCast();
            _toast("CLASH PULSE ENGAGED.");
            _refresh.Refresh();
        }
    }

    /// <summary>Starts a clash in Command Phase, or toggles Tactical Freeze while a clash is running.</summary>
    public void StartOrTogglePause()
    {
        if (_state.Session is not { } session)
        {
            return;
        }

        BattleSnapshot battle = session.GetSnapshot();
        if (battle.Flow.Pulse.CanStart)
        {
            StartClash();
        }
        else if (CanFreeze(battle.Flow))
        {
            TogglePause();
        }
    }

    /// <summary>Freezes or resumes a running clash so the player can inspect live unit telemetry mid-fight.</summary>
    public void TogglePause()
    {
        if (_state.Session is not { } session || !CanFreeze(session.GetSnapshot().Flow))
        {
            return;
        }

        _state.Pace.TogglePause();
        _state.Sfx?.PlayUiClick();
        _toast(_state.Pace.IsPaused
            ? "TACTICAL PAUSE — hover units to inspect, . to step 1 tick."
            : "CLASH RESUMED.");
        _refresh.Refresh();
    }

    /// <summary>Advances the simulation by one deterministic combat tick while frozen mid-clash.</summary>
    public void StepOneTick()
    {
        if (!_state.Pace.IsPaused || _state.Session is not { } session || !CanFreeze(session.GetSnapshot().Flow))
        {
            return;
        }

        if (_state.Binding.Presenter.AdvanceClash(session, 1))
        {
            _state.Sfx?.PlayUiClick();
            _refresh.Refresh();
        }
    }

    private static bool CanFreeze(BattleFlowSnapshot flow) =>
        flow.Outcome == BattleOutcome.InProgress && flow.Phase == BattlePhase.ClashPulse;
}
