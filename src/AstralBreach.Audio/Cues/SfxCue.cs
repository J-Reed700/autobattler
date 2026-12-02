using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Cues;

/// <summary>One row of the <see cref="SfxCueTable"/>: how a cue sounds and how it is played.</summary>
public sealed class SfxCue
{
    public SfxCue(SfxCueId id, string overrideName, Func<ISfxRecipe> createRecipe, float volumeDb, int cooldownMs, float pitchJitter)
    {
        if (!Enum.IsDefined(id))
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown cue.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(overrideName);
        ArgumentNullException.ThrowIfNull(createRecipe);
        if (!float.IsFinite(volumeDb))
        {
            throw new ArgumentOutOfRangeException(nameof(volumeDb), volumeDb, "Volume must be a finite dB value.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(cooldownMs);
        if (!(pitchJitter >= 0.0f && pitchJitter < 1.0f))
        {
            throw new ArgumentOutOfRangeException(nameof(pitchJitter), pitchJitter, "Pitch jitter must lie in [0, 1) so the pitch scale stays positive.");
        }

        Id = id;
        OverrideName = overrideName;
        CreateRecipe = createRecipe;
        VolumeDb = volumeDb;
        CooldownMs = cooldownMs;
        PitchJitter = pitchJitter;
    }

    public SfxCueId Id { get; }

    /// <summary>File name, without extension, of a recorded sound that replaces the synthesized one when present.</summary>
    public string OverrideName { get; }

    /// <summary>Creates the recipe for one render; pass it to <see cref="SfxRenderer.Render"/>.</summary>
    public Func<ISfxRecipe> CreateRecipe { get; }

    public float VolumeDb { get; }

    /// <summary>Minimum milliseconds between two plays of this cue; a play inside the window is dropped. 0 never throttles.</summary>
    public int CooldownMs { get; }

    /// <summary>Largest random pitch-scale deviation per play, as a fraction of 1. 0 always plays at the recorded pitch.</summary>
    public float PitchJitter { get; }
}
