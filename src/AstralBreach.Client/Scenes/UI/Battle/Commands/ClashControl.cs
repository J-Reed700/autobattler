using AstralBreach.Client.Scenes.UI.Battle.Flow;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>Starts a clash pulse, from the START CLASH button or Space, with the player's aim dropped.</summary>
internal sealed class ClashControl
{
    private readonly BattleScreenState _state;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and its presenter, the player's selection, the clash's pace and kill streak.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle once the clash has started.</param>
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
            _refresh.Refresh(resetActors: false);
        }
    }
}
