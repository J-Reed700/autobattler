using AstralBreach.Audio.Cues;
using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// Real playback: each cue's stream from the <see cref="SfxStreamBank"/>, played on a pooled voice exactly as the
/// <see cref="SfxPlayPlanner"/> plans it. Everything here applies a decision made elsewhere.
/// </summary>
public sealed class SfxPlayback : ISfxOutput
{
    private readonly SfxStreamBank _streams;
    private readonly SfxVoicePool _voices;
    private readonly SfxPlayPlanner _planner;

    private SfxPlayback(SfxStreamBank streams, SfxVoicePool voices, SfxPlayPlanner planner)
    {
        _streams = streams;
        _voices = voices;
        _planner = planner;
    }

    /// <summary>The game's playback: pitch seeded from the clock it is started at, cooldowns timed by the system clock.</summary>
    public static SfxPlayback Start(Node owner) =>
        Start(owner, SfxStreamBank.LoadOrBake, SfxPitchJitter.SeededFrom(System.Environment.TickCount64), () => System.Environment.TickCount64);

    /// <summary>
    /// Bakes every cue through <paramref name="bake"/>, then attaches the voice pool to <paramref name="owner"/>.
    /// Baking comes before the voices, so a bake that throws leaves no silent players behind. Only the engine check
    /// passes its own arguments: a fixed seed and clock, so it knows every plan in advance, and a bake that fails.
    /// </summary>
    /// <param name="owner">The node the voices are attached under.</param>
    /// <param name="bake">Loads or bakes every cue's stream.</param>
    /// <param name="pitch">The jitter every play's pitch is drawn from.</param>
    /// <param name="nowMs">The clock the cooldowns are timed by, in milliseconds.</param>
    internal static SfxPlayback Start(Node owner, Func<SfxStreamBank> bake, SfxPitchJitter pitch, Func<long> nowMs)
    {
        ArgumentNullException.ThrowIfNull(bake);
        ArgumentNullException.ThrowIfNull(pitch);
        ArgumentNullException.ThrowIfNull(nowMs);
        SfxStreamBank streams = bake();
        SfxVoicePool voices = SfxVoicePool.AttachTo(owner);
        var planner = new SfxPlayPlanner(new SfxCooldownGate(nowMs), pitch);
        return new SfxPlayback(streams, voices, planner);
    }

    public void Play(SfxCueId id)
    {
        if (_planner.Plan(id, _voices.IsBusy) is SfxPlayPlan plan)
        {
            _voices.Play(plan, _streams.StreamFor(plan.Cue));
        }
    }
}
