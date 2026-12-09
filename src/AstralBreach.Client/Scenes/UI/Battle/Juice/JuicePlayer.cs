using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// Plays a batch's <see cref="JuicePlan"/> on the battle screen, in the plan's order: the toasts, the kill streak's
/// camera punch, the moment callout, the boss's entrance taunt, the commander's bark, then the sound cues.
/// </summary>
internal sealed class JuicePlayer
{
    private readonly Action<string> _toast;
    private readonly HexBoard3DView _board;
    private readonly MomentCallout _callout;
    private readonly CommanderBarkOverlay _barks;

    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="board">The board, whose camera a kill streak punches.</param>
    /// <param name="callout">The center-screen moment callout.</param>
    /// <param name="barks">The commander's barks and the bosses' taunts.</param>
    public JuicePlayer(Action<string> toast, HexBoard3DView board, MomentCallout callout, CommanderBarkOverlay barks)
    {
        _toast = toast;
        _board = board;
        _callout = callout;
        _barks = barks;
    }

    /// <summary>Plays <paramref name="plan"/>, with <paramref name="commander"/> barking and on <paramref name="sfx"/>, if any.</summary>
    public void Play(JuicePlan plan, CommanderDefinition commander, SfxManager? sfx)
    {
        foreach (string toast in plan.Toasts)
        {
            _toast(toast);
        }

        if (plan.CameraPunch is { } punch)
        {
            _board.TriggerCameraPunch(punch);
        }

        if (plan.Callout is { } callout)
        {
            _callout.Show(callout.Headline, BattleScreenPalette.Of(callout.Tone));
        }

        if (plan.BossTaunt is { } boss)
        {
            if (boss.PhaseNumber is int phaseNumber)
            {
                _barks.ShowBossPhaseTaunt(boss.DefId, boss.Name, phaseNumber, boss.PortraitStage);
            }
            else
            {
                _barks.ShowBossEntranceTaunt(boss.DefId, boss.Name, delaySeconds: BarkCues.BossTauntOnArrivalSeconds, boss.PortraitStage);
            }
        }

        if (plan.Bark is { } bark)
        {
            _barks.TryBark(commander.UnitDefId, commander.FactionTag, bark);
        }

        PlaySounds(plan.Sounds, sfx);
    }

    private static void PlaySounds(IReadOnlyList<SfxCueId> sounds, SfxManager? sfx)
    {
        if (sfx is null)
        {
            return;
        }

        foreach (SfxCueId cue in sounds)
        {
            BattleSounds.Play(sfx, cue);
        }
    }
}
