using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Plays a battle with the battle autopilot and settles it into the run. A run's first battle is first settled
/// unfinished, which is refused, and has its mode set to the one it already has, which rebuilds the battle.
/// </summary>
internal sealed class BattleVisit(ExplorationContext context)
{
    private bool _probed;

    /// <returns>False when the battle could not be finished, which ends the characterized run.</returns>
    public bool Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        RunRecorder recorder = context.Recorder;
        if (!_probed)
        {
            _probed = true;
            recorder.Refused($"complete the unfinished battle", RunOperationError.BattleStillInProgress,
                s => s.CompleteActiveBattle(context.OwnedCosmetics));
            BattleModeKind mode = snapshot.Settings.Mode;
            recorder.Do($"set mode {mode} in battle", s => s.SetMode(mode));
        }

        BattleSession battle = context.Session.ActiveBattle
            ?? throw new InvalidOperationException("The run is in battle but has no battle under way.");
        BattleRecord record = BattleAutopilot.Play(battle);
        RunOperationResult result = recorder.Do($"battle {record.Describe()}", s => s.CompleteActiveBattle(context.OwnedCosmetics));
        return result.Succeeded;
    }
}
