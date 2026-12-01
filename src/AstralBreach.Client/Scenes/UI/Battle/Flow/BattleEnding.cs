using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Ends the battle in play once its outcome is in: the run settles the battle, then the screen plays its end and
/// shows its reward, or hands the run on when the battle ended the act or the run. A refused settlement stops here.
/// </summary>
internal sealed class BattleEnding
{
    private readonly BattleScreenState _state;
    private readonly CommanderBarkOverlay _barks;
    private readonly RewardView _reward;
    private readonly Action _runEnded;

    /// <param name="state">The bound run and its battle.</param>
    /// <param name="barks">Plays the commander's victory bark.</param>
    /// <param name="reward">Shows the battle's reward.</param>
    /// <param name="runEnded">Tells the game the battle ended the act or the run.</param>
    public BattleEnding(BattleScreenState state, CommanderBarkOverlay barks, RewardView reward, Action runEnded)
    {
        _state = state;
        _barks = barks;
        _reward = reward;
        _runEnded = runEnded;
    }

    /// <summary>Ends the battle in play, which ended as <paramref name="battle"/> shows.</summary>
    public void Handle(BattleSnapshot battle)
    {
        if (!_state.Binding.Presenter.CompleteBattle())
        {
            return;
        }

        _state.EndSession();
        RunSnapshot afterBattle = _state.Binding.Run.GetSnapshot();
        BattleEnd end = BattleEnd.For(battle.Flow.Outcome, afterBattle.Phase);
        if (end.IsVictory)
        {
            CommanderDefinition commander = afterBattle.Commander.Definition;
            _barks.TryTriggerCommanderBark(
                commander.UnitDefId,
                commander.FactionTag,
                CommanderBarkOverlay.BarkTrigger.Victory,
                force: true);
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
