using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Audio;
using Godot;
using static AstralBreach.Client.Diagnostics.SfxCheck;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Starts an <see cref="SfxManager"/> the way the game does, its production start with the system clock and a
/// clock-seeded pitch, on a stand-in display name. Nothing it plays is known in advance, so it checks what holds
/// for any seed and start time: the full voice pool, a replay inside the cue's cooldown dropped and one after it
/// played, and each play's stream, volume and a pitch inside the cue's jitter.
/// </summary>
internal static class SfxProductionStartCheck
{
    // Enough past the cooldown that the replay cannot land inside it on a slow or busy machine.
    private const int CooldownMarginMs = 50;

    // A float pitch drawn from a double; looser than any rounding, tighter than any real overshoot.
    private const double PitchTolerance = 1e-6;

    /// <summary>Runs the check under <paramref name="host"/>; returns what it verified, or throws at the first failure.</summary>
    /// <param name="host">A node in the scene tree, as GameApp is for the game's manager.</param>
    /// <param name="expectedStreams">Streams already matched against the golden: what each voice must hold.</param>
    public static string Run(Node host, SfxStreamBank expectedStreams)
    {
        ArgumentNullException.ThrowIfNull(expectedStreams);

        // The longest cooldown of a jittered cue: "immediately" is furthest inside it, and its pitch is drawn.
        SfxCue cue = SfxCueTable.All.Where(c => c.PitchJitter > 0.0f).MaxBy(c => c.CooldownMs)
            ?? throw new InvalidOperationException("The cue table has no jittered cue.");
        int waitMs = cue.CooldownMs + CooldownMarginMs;
        SfxManager manager = SfxCheckManagers.Production();
        AudioStreamPlayer[] voices = SfxCheckManagers.AttachWithVoices(host, manager);
        AudioServer.Lock();
        try
        {
            SfxManagerPlays.Play(manager, cue.Id);
            RequireSounding(voices, 1, $"after one {cue.OverrideName}");
            SfxManagerPlays.Play(manager, cue.Id);
            RequireSounding(voices, 1, $"after replaying {cue.OverrideName} at once, inside its {cue.CooldownMs} ms cooldown");
            Thread.Sleep(waitMs);
            SfxManagerPlays.Play(manager, cue.Id);
            RequireSounding(voices, 2, $"after replaying {cue.OverrideName} {waitMs} ms later");
            foreach (AudioStreamPlayer voice in voices.Where(v => v.Playing))
            {
                RequirePlays(voice, cue, expectedStreams);
            }
        }
        finally
        {
            SfxCheckManagers.StopAll(voices);
            AudioServer.Unlock();
        }

        return $"the game's start, clock and pitch seed: {voices.Length} voices; {cue.OverrideName} replayed at once is " +
            $"dropped and {waitMs} ms later plays again, with its stream and volume and a pitch inside ±{cue.PitchJitter}";
    }

    private static void RequireSounding(AudioStreamPlayer[] voices, int expected, string when)
    {
        int sounding = voices.Count(voice => voice.Playing);
        Require(sounding == expected, $"{sounding} voices play {when}, not {expected}.");
    }

    private static void RequirePlays(AudioStreamPlayer voice, SfxCue cue, SfxStreamBank expectedStreams)
    {
        string where = $"{cue.OverrideName} on {voice.Name}";
        Require(
            Math.Abs(voice.PitchScale - 1.0) <= cue.PitchJitter + PitchTolerance,
            $"{where} plays at pitch {voice.PitchScale}, outside 1 ± {cue.PitchJitter}.");
        RequireSoundsAsCue(voice, cue, expectedStreams, where);
    }
}
