using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Moves the battle screen on by a frame: the moment callout plays on, a battle whose outcome is in is ended once, a
/// hitstop holds the action, and a running clash advances by the ticks the frame plays.
/// </summary>
internal sealed class BattleFrame
{
    private readonly BattleScreenState _state;
    private readonly MomentCallout _callout;
    private readonly BattleEnding _ending;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound battle, the player's selection and the clash's pace.</param>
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
            if (!_state.CompletionHandled)
            {
                _state.MarkCompletionHandled();
                _ending.Handle(battle);
            }

            return;
        }

        if (_state.Pace.IsHeld)
        {
            _state.Pace.SpendHitstop((float)delta);
            return;
        }

        if (battle.Flow.Phase == BattlePhase.ClashPulse)
        {
            PlayClash(session, battle.Flow.Mode, delta);
        }
    }

    // The running clash advances by the ticks the frame plays at the picked speed.
    private void PlayClash(BattleSession session, BattleModeKind mode, double delta)
    {
        int ticks = _state.Pace.AdvanceClock(delta, mode, _state.Selection.IsCardFocused);
        if (ticks > 0)
        {
            session.Execute(new AdvanceTicksCommand(ticks));
            _refresh.Refresh(resetActors: false);
        }
    }
}
