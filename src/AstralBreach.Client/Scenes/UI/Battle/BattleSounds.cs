using System.Collections.Frozen;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// Plays a sound cue the battle screen decided on, through the sound effect manager's own method for that cue, so the
/// Godot-free decisions can name their sounds by cue.
/// </summary>
internal static class BattleSounds
{
    private static readonly FrozenDictionary<SfxCueId, Action<SfxManager>> Players = new Dictionary<SfxCueId, Action<SfxManager>>
    {
        [SfxCueId.Deploy] = sfx => sfx.PlayDeploy(),
        [SfxCueId.Promote] = sfx => sfx.PlayPromote(),
        [SfxCueId.Attack] = sfx => sfx.PlayAttack(),
        [SfxCueId.AbilityCast] = sfx => sfx.PlayAbilityCast(),
        [SfxCueId.Shield] = sfx => sfx.PlayShield(),
        [SfxCueId.Damage] = sfx => sfx.PlayDamage(),
        [SfxCueId.CriticalHit] = sfx => sfx.PlayCriticalHit(),
        [SfxCueId.ShieldBreak] = sfx => sfx.PlayShieldBreak(),
        [SfxCueId.UnitDeath] = sfx => sfx.PlayUnitDeath(),
        [SfxCueId.HeroDeploy] = sfx => sfx.PlayHeroDeploy(),
        [SfxCueId.WaveHorn] = sfx => sfx.PlayWaveHorn(),
        [SfxCueId.StatusProc] = sfx => sfx.PlayStatusProc(),
        [SfxCueId.KnockbackCollision] = sfx => sfx.PlayKnockbackCollision(),
        [SfxCueId.PolarityShift] = sfx => sfx.PlayPolarityShift(),
        [SfxCueId.Victory] = sfx => sfx.PlayVictory(),
        [SfxCueId.Defeat] = sfx => sfx.PlayDefeat(),
        [SfxCueId.ActClear] = sfx => sfx.PlayActClear()
    }.ToFrozenDictionary();

    /// <summary>Plays <paramref name="cue"/> on <paramref name="sfx"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The battle screen plays no such cue.</exception>
    public static void Play(SfxManager sfx, SfxCueId cue)
    {
        if (!Players.TryGetValue(cue, out Action<SfxManager>? play))
        {
            throw new ArgumentOutOfRangeException(nameof(cue), cue, "The battle screen plays no such sound cue.");
        }

        play(sfx);
    }
}
