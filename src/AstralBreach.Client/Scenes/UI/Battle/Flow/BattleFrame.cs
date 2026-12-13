using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Moves the battle screen on by a frame: the moment callout plays on, a battle whose outcome is in is ended once, a
/// tactical freeze or hitstop holds the action, and a running clash advances by the ticks the frame plays.
/// </summary>
internal sealed class BattleFrame
{
    private readonly BattleScreenState _state;
    private readonly MomentCallout _callout;
    private readonly BattleEnding _ending;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle and its presenter, the player's selection and the clash's pace.</param>
    /// <param name="callout">The moment callout, which plays on each frame.</param>
    /// <param name="ending">Ends the battle once its outcome is in.</param>
    /// <param name="refresh">Shows the battle once the clash advanced.</param>
    public BattleFrame(BattleScreenState state, MomentCallout callout, BattleEnding ending, BattleRefresh refresh)
    {
        _state = state;
        _callout = callout;
        _ending = ending;
        _refresh = refresh;
    }

    /// <summary>Moves the screen on by <paramref name="delta"/> seconds.</summary>
    public void Advance(double delta)
    {
        _callout.Advance((float)delta);
        if (_state.Session is not { } session)
        {
            return;
        }

        BattleSnapshot battle = session.GetSnapshot();
        if (battle.Flow.Outcome != BattleOutcome.InProgress)
        {
            _state.Pace.Resume();
            if (!_state.CompletionHandled)
            {
                _state.MarkCompletionHandled();
                _ending.Handle(battle);
            }

            return;
        }

        if (battle.Flow.Phase != BattlePhase.ClashPulse)
        {
            ReleaseStalePause();
            return;
        }

        if (_state.Pace.IsPaused)
        {
            return;
        }

        if (_state.Pace.IsHeld)
        {
            _state.Pace.SpendHitstop((float)delta);
            return;
        }

        PlayClash(session, battle.Flow.Mode, delta);
    }

    private void ReleaseStalePause()
    {
        if (_state.Pace.IsPaused)
        {
            _state.Pace.Resume();
            _refresh.Refresh();
        }
    }

    // The running clash advances by the ticks the frame plays at the picked speed, and is shown once it has.
    private void PlayClash(BattleSession session, BattleModeKind mode, double delta)
    {
        int ticks = _state.Pace.AdvanceClock(delta, mode, _state.Selection.IsCardFocused);
        if (ticks > 0 && _state.Binding.Presenter.AdvanceClash(session, ticks))
        {
            _refresh.Refresh();
        }
    }
}
