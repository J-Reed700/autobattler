using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Audio;
using Godot;
using static AstralBreach.Client.Diagnostics.SfxCheck;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Plays every cue through a real <see cref="SfxManager"/> inside the engine and checks what its players hold. The
/// plain tests pin every playback decision; this pins the Godot lines that apply them: the voices created under the
/// manager, whether a voice is still sounding, the stream, volume and pitch set on the voice a play was planned
/// for, and muting.
/// <para>
/// The manager starts with a fixed pitch seed and a clock the check moves, so a second <see cref="SfxPlayPlanner"/>
/// built the same way, asked about the same voices, knows every plan before the manager plays it. The audio driver
/// stays locked while cues play, so the mixer cannot finish a short cue before its voice is inspected; that leaves
/// every voice busy, so one voice is stopped by hand to check that an idle voice is found before one is stolen.
/// </para>
/// </summary>
internal sealed class SfxPlaybackCheck
{
    // Any tick works; a fixed one makes every play's pitch known in advance.
    private const long PitchSeedTick = 123_456_789;

    private readonly SfxStreamBank _expectedStreams;
    private readonly SfxManager _manager;
    private readonly SfxPlayPlanner _expectedPlans;
    private AudioStreamPlayer[] _voices = [];
    private long _nowMs;

    private SfxPlaybackCheck(SfxStreamBank expectedStreams)
    {
        _expectedStreams = expectedStreams;
        _manager = SfxCheckManagers.StartedBy(
            owner => SfxPlayback.Start(owner, SfxStreamBank.LoadOrBake, SfxPitchJitter.SeededFrom(PitchSeedTick), () => _nowMs));
        _expectedPlans = new SfxPlayPlanner(new SfxCooldownGate(() => _nowMs), SfxPitchJitter.SeededFrom(PitchSeedTick));
    }

    /// <summary>Runs the check under <paramref name="host"/>; returns what it verified, or throws at the first failure.</summary>
    /// <param name="host">A node in the scene tree, as GameApp is for the game's manager.</param>
    /// <param name="expectedStreams">Streams already matched against the golden: what each voice must hold.</param>
    public static string Run(Node host, SfxStreamBank expectedStreams)
    {
        ArgumentNullException.ThrowIfNull(expectedStreams);
        var check = new SfxPlaybackCheck(expectedStreams);
        check._voices = SfxCheckManagers.AttachWithVoices(host, check._manager);
        AudioServer.Lock();
        try
        {
            SfxPlayPlan last = check.EveryCuePlaysOnItsPlannedVoice("unmuted");
            check.AnIdleVoiceIsFoundBeforeOneIsStolen(last.Voice);
            check.MutingSilencesEveryCue();
            check.EveryCuePlaysOnItsPlannedVoice("after unmuting");
        }
        finally
        {
            SfxCheckManagers.StopAll(check._voices);
            AudioServer.Unlock();
        }

        return $"{check._voices.Length} voices under SfxManager; every cue played on its planned voice with its stream, " +
            "volume and pitch; an idle voice is reused before a busy one is stolen; a muted play sounds nothing; " +
            "unmuting plays again";
    }

    /// <summary>Plays every cue once, in table order; returns the last cue's plan.</summary>
    private SfxPlayPlan EveryCuePlaysOnItsPlannedVoice(string round)
    {
        SfxPlayPlan plan = default;
        foreach (SfxCue cue in SfxCueTable.All)
        {
            plan = PlayAsPlanned(cue, round);
        }

        return plan;
    }

    /// <summary>
    /// Every voice is busy, so the rotation would steal the one just past <paramref name="lastVoice"/>. Stopping
    /// <paramref name="lastVoice"/>, the one it reaches last, leaves it the only idle voice: the next play must find it.
    /// </summary>
    private void AnIdleVoiceIsFoundBeforeOneIsStolen(int lastVoice)
    {
        Require(_voices.All(voice => voice.Playing), "Not every voice is still playing; the audio driver should be locked.");
        _voices[lastVoice].Stop();
        _nowMs += SfxCueTable.All.Max(cue => cue.CooldownMs);
        SfxPlayPlan plan = PlayAsPlanned(SfxCueTable.All[0], "idle voice");
        Require(plan.Voice == lastVoice, $"The expected plan took voice {plan.Voice}, not idle voice {lastVoice}; the check no longer tests reuse.");
    }

    private SfxPlayPlan PlayAsPlanned(SfxCue cue, string round)
    {
        SfxPlayPlan plan = _expectedPlans.Plan(cue.Id, voice => _voices[voice].Playing)
            ?? throw new InvalidOperationException($"{cue.Id} was dropped by its cooldown; the check's clock should be past it.");
        SfxManagerPlays.Play(_manager, cue.Id);
        RequireVoiceHolds(plan, cue, $"{cue.OverrideName} ({round}) on voice {plan.Voice}");
        return plan;
    }

    private void RequireVoiceHolds(SfxPlayPlan plan, SfxCue cue, string where)
    {
        AudioStreamPlayer voice = _voices[plan.Voice];
        Require(voice.Playing, $"{where} is not playing.");
        Require(voice.PitchScale.Equals(plan.PitchScale), $"{where} plays at pitch {voice.PitchScale}, not the planned {plan.PitchScale}.");
        RequireSoundsAsCue(voice, cue, _expectedStreams, where);
    }

    /// <summary>
    /// Stops every voice, moves the clock past every cooldown so the next round is admitted, then plays every cue
    /// muted: none may sound.
    /// </summary>
    private void MutingSilencesEveryCue()
    {
        SfxCheckManagers.StopAll(_voices);
        _nowMs += SfxCueTable.All.Max(cue => cue.CooldownMs);
        _manager.Muted = true;
        Require(_manager.Muted, "SfxManager.Muted reads false right after being set to true.");
        foreach (SfxCue cue in SfxCueTable.All)
        {
            SfxManagerPlays.Play(_manager, cue.Id);
        }

        int sounding = _voices.Count(voice => voice.Playing);
        Require(sounding == 0, $"{sounding} voices play after every cue was played muted.");
        _manager.Muted = false;
        Require(!_manager.Muted, "SfxManager.Muted reads true right after being set to false.");
    }
}
