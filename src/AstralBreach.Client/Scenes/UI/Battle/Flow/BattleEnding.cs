using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Client.Scenes.UI.Battle.Telemetry;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Ends the battle in play once its outcome is in: captures final causal telemetry, the run settles the battle, then
/// the screen plays its end and shows its reward, or hands the run on when the battle ended the act or the run.
/// </summary>
internal sealed class BattleEnding
{
    private readonly BattleScreenState _state;
    private readonly CommanderBarkOverlay _barks;
    private readonly BattleRecountDrawer _recount;
    private readonly RewardView _reward;
    private readonly Action _runEnded;

    /// <param name="state">The bound run and its battle.</param>
    /// <param name="barks">Plays the commander's victory bark.</param>
    /// <param name="recount">Closes the live recount drawer when the fight finishes.</param>
    /// <param name="reward">Shows the battle's reward.</param>
    /// <param name="runEnded">Tells the game the battle ended the act or the run.</param>
    public BattleEnding(
        BattleScreenState state,
        CommanderBarkOverlay barks,
        BattleRecountDrawer recount,
        RewardView reward,
        Action runEnded)
    {
        _state = state;
        _barks = barks;
        _recount = recount;
        _reward = reward;
        _runEnded = runEnded;
    }

    /// <summary>Ends the battle in play, which ended as <paramref name="battle"/> shows.</summary>
    public void Handle(BattleSnapshot battle)
    {
        BattleSession session = _state.Session ?? throw new InvalidOperationException("Battle ended with no active session.");
        _state.RecordFinalTelemetry(session.GetTelemetry());
        if (!_state.Binding.Presenter.CompleteBattle())
        {
            return;
        }

        _recount.Close();
        _state.EndSession();
        RunSnapshot afterBattle = _state.Binding.Run.GetSnapshot();
        BattleEnd end = BattleEnd.For(battle.Flow.Outcome, afterBattle.Phase);
        if (end.IsVictory)
        {
            CommanderDefinition commander = afterBattle.Commander.Definition;
            _barks.BarkNow(commander.UnitDefId, commander.FactionTag, CommanderBarkOverlay.BarkTrigger.Victory);
        }

        if (end.Sound is { } sound && _state.Sfx is { } sfx)
        {
            BattleSounds.Play(sfx, sound);
        }

        if (end.EndsRun)
        {
            _runEnded();
            return;
        }

        _reward.Show();
    }
}
