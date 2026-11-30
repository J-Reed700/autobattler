using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// How the engine check fails: by throwing, so <see cref="SfxEngineCheck"/> reports the first broken expectation
/// and quits with exit code 1 instead of running on with the playback in an unknown state.
/// </summary>
internal static class SfxCheck
{
    public static void Require(bool holds, string failure)
    {
        if (!holds)
        {
            throw new InvalidOperationException(failure);
        }
    }

    /// <summary>
    /// Requires <paramref name="voice"/> to sound as <paramref name="cue"/> does: at the cue's volume, holding the
    /// stream <paramref name="expectedStreams"/> holds for it. Pitch is left to the caller, since only it knows
    /// whether the pitch was planned in advance or can only be bounded.
    /// </summary>
    public static void RequireSoundsAsCue(AudioStreamPlayer voice, SfxCue cue, SfxStreamBank expectedStreams, string where)
    {
        ArgumentNullException.ThrowIfNull(voice);
        ArgumentNullException.ThrowIfNull(cue);
        ArgumentNullException.ThrowIfNull(expectedStreams);
        Require(voice.VolumeDb.Equals(cue.VolumeDb), $"{where} plays at {voice.VolumeDb} dB, not the cue's {cue.VolumeDb} dB.");
        string expected = SfxGoldenLines.Line(cue, expectedStreams.StreamFor(cue.Id));
        string actual = SfxGoldenLines.Line(cue, voice.Stream);
        Require(actual == expected, $"{where} holds the wrong stream:\n  expected {expected}\n  actual   {actual}");
    }
}
