using AstralBreach.Application.Commands;
using AstralBreach.Client.Scenes.UI.Battle.Flow;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>Starts a clash pulse, from the START CLASH button or Space, with the player's aim dropped.</summary>
internal sealed class ClashControl
{
    private readonly BattleScreenState _state;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle, the player's selection, the clash's pace and kill streak.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle once the clash has started.</param>
    public ClashControl(BattleScreenState state, Action<string> toast, BattleRefresh refresh)
    {
        _state = state;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>
    /// Starts a clash pulse: the aim is dropped and the clock and kill streak start afresh, then the battle starts the
    /// pulse, or refuses it without a word.
    /// </summary>
    public void StartClash()
    {
        if (_state.Session is not { } session)
        {
            return;
        }

        _state.Selection.Clear();
        _state.Pace.RestartClock();
        _state.RestartStreak();
        if (session.Execute(new StartClashPulseCommand()).Succeeded)
        {
            _state.Sfx?.PlayAbilityCast();
            _toast("CLASH PULSE ENGAGED.");
            _refresh.Refresh(resetActors: false);
        }
    }
}
