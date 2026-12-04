using AstralBreach.Audio.Cues;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>How the screen plays a battle's end, once the run has settled it.</summary>
/// <param name="IsVictory">Whether the player won, which the commander barks about.</param>
/// <param name="Sound">The fanfare the end plays, if any.</param>
/// <param name="EndsRun">Whether the battle ended the act or the run, so no reward shows.</param>
internal sealed record BattleEnd(bool IsVictory, SfxCueId? Sound, bool EndsRun)
{
    /// <summary>The end of a battle with <paramref name="outcome"/>, after which the run moved to <paramref name="phase"/>.</summary>
    public static BattleEnd For(BattleOutcome outcome, RunPhase phase)
    {
        bool isVictory = outcome == BattleOutcome.Victory;
        return new BattleEnd(
            isVictory,
            isVictory ? VictorySound(phase) : SfxCueId.Defeat,
            phase is RunPhase.Victory or RunPhase.Defeat or RunPhase.ActTransition);
    }

    private static SfxCueId? VictorySound(RunPhase phase) => phase switch
    {
        RunPhase.Victory => SfxCueId.ActClear,
        // ActTransition fanfare is owned by GameApp.SyncCurrentPhaseScreen to avoid double-triggering.
        RunPhase.ActTransition => null,
        RunPhase.BattleReward
            or RunPhase.MapNavigation
            or RunPhase.InBattle
            or RunPhase.ForgeCamp
            or RunPhase.VoidMarket
            or RunPhase.AnomalyShrine
            or RunPhase.Defeat
            or RunPhase.TreasureVault
            or RunPhase.ArmoryRelay => SfxCueId.Victory,
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, "Unsupported run phase.")
    };
}
