using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// Turns a cue into a <see cref="SfxPlayPlan"/> as the <see cref="SfxCueTable"/> says: the cue's cooldown decides
/// whether it plays, the voice rotation picks the voice, and the cue's volume and pitch jitter set the rest.
/// </summary>
public sealed class SfxPlayPlanner
{
    /// <summary>How many cues can sound at once; the voice pool is built with exactly this many players.</summary>
    public const int VoicePoolSize = 12;

    private readonly SfxCooldownGate _cooldowns;
    private readonly SfxPitchJitter _pitch;
    private readonly VoiceRotation _voices = new(VoicePoolSize);

    public SfxPlayPlanner(SfxCooldownGate cooldowns, SfxPitchJitter pitch)
    {
        ArgumentNullException.ThrowIfNull(cooldowns);
        ArgumentNullException.ThrowIfNull(pitch);
        _cooldowns = cooldowns;
        _pitch = pitch;
    }

    /// <summary>
    /// Plans a play of <paramref name="id"/>, claiming its voice and drawing its pitch, unless its cooldown drops it.
    /// A dropped play claims no voice and draws no pitch.
    /// </summary>
    /// <param name="id">The cue to play.</param>
    /// <param name="isVoiceBusy">Whether the pooled voice at an index is still sounding.</param>
    /// <returns>The plan to apply, or <c>null</c> when the cooldown drops the play.</returns>
    public SfxPlayPlan? Plan(SfxCueId id, Func<int, bool> isVoiceBusy)
    {
        ArgumentNullException.ThrowIfNull(isVoiceBusy);
        SfxCue cue = SfxCueTable.Get(id);
        if (!_cooldowns.TryAdmit(id, cue.CooldownMs))
        {
            return null;
        }

        int voice = _voices.Select(isVoiceBusy);
        _voices.Claim(voice);
        return new SfxPlayPlan(id, voice, cue.VolumeDb, _pitch.NextScale(cue.PitchJitter));
    }
}
