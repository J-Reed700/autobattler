using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The game's sound-effect node: one method per cue for dry, gritty sci-fi foley and weaponry. It holds no sound
/// logic of its own. <see cref="SfxController"/> decides whether a play is heard (muted, headless) and when playback
/// starts; <see cref="SfxPlayback"/> plays the cue, synthesized by the Godot-free <c>AstralBreach.Audio</c> project
/// unless a recorded override replaces it.
/// </summary>
public sealed partial class SfxManager : Node
{
    private readonly SfxController _controller;

    public SfxManager()
        : this(DisplayServer.GetName)
    {
    }

    /// <summary>
    /// The game's manager on a stand-in display: the engine check (<c>Diagnostics/SfxEngineCheck</c>) runs headless,
    /// so it names a display that can play and gets the production start, system clock and pitch seed included.
    /// </summary>
    /// <param name="displayServerName">Reads the display server's name.</param>
    internal SfxManager(Func<string> displayServerName)
        : this(displayServerName, SfxPlayback.Start)
    {
    }

    /// <summary>
    /// For the engine check's deterministic part, which starts playback with a fixed pitch seed and clock so it knows
    /// every plan in advance, and for its failed-start part. A failed start goes to Godot's error log.
    /// </summary>
    /// <param name="displayServerName">Reads the display server's name.</param>
    /// <param name="startPlayback">Starts playback with its voices under the given node, this manager.</param>
    internal SfxManager(Func<string> displayServerName, Func<Node, ISfxOutput> startPlayback)
    {
        ArgumentNullException.ThrowIfNull(startPlayback);
        _controller = new SfxController(displayServerName, () => startPlayback(this), ReportStartFailure);
    }

    /// <summary>
    /// When <c>true</c>, all sound playback is suppressed without error.
    /// </summary>
    public bool Muted
    {
        get => _controller.Muted;
        set => _controller.Muted = value;
    }

    public override void _Ready()
    {
        _controller.EnsureStarted();
    }

    // Sound is optional, so a start that fails is logged where a player or tester sees it, not thrown into the game.
    private static void ReportStartFailure(Exception failure) =>
        GD.PushError($"Sound effects are off for this session: playback failed to start. {failure}");

    /// <summary>18ms crisp tactile micro-switch click.</summary>
    public void PlayUiClick() => _controller.Play(SfxCueId.UiClick);

    /// <summary>42ms dry matte cardstock slide and edge snap.</summary>
    public void PlayCardSelect() => _controller.Play(SfxCueId.CardSelect);

    /// <summary>Heavy armored boot drop followed by pneumatic metallic latch lock.</summary>
    public void PlayDeploy() => _controller.Play(SfxCueId.Deploy);

    /// <summary>Blacksmith anvil / hydraulic lock strike with damped inharmonic steel ring and pressure vent hiss.</summary>
    public void PlayPromote() => _controller.Play(SfxCueId.Promote);

    /// <summary>Visceral kinetic rifle / railgun crack with ballistic muzzle punch and filtered tail.</summary>
    public void PlayAttack() => _controller.Play(SfxCueId.Attack);

    /// <summary>Heavy plasma / reactor discharge roar with saturated broadband crackle burst.</summary>
    public void PlayAbilityCast() => _controller.Play(SfxCueId.AbilityCast);

    /// <summary>Tight electromagnetic capacitor lock hum pulse with crisp mechanical relay click.</summary>
    public void PlayShield() => _controller.Play(SfxCueId.Shield);

    /// <summary>Dull heavy ballistic / armor impact thud with low-passed crunch noise.</summary>
    public void PlayDamage() => _controller.Play(SfxCueId.Damage);

    /// <summary>Heavy mechanical latch click followed by solid metal slug seating thud.</summary>
    public void PlayPurchase() => _controller.Play(SfxCueId.Purchase);

    /// <summary>Understated dark-sci-fi power-down lock with warm low fifth bass swell.</summary>
    public void PlayVictory() => _controller.Play(SfxCueId.Victory);

    /// <summary>Deep hollow sub-bass shutdown drone.</summary>
    public void PlayDefeat() => _controller.Play(SfxCueId.Defeat);

    /// <summary>Heavy anti-materiel cannon crack with deep sub-drop and crunching steel armor breach.</summary>
    public void PlayCriticalHit() => _controller.Play(SfxCueId.CriticalHit);

    /// <summary>Sharp dry ceramic / composite plate shatter with pressure blowoff hiss.</summary>
    public void PlayShieldBreak() => _controller.Play(SfxCueId.ShieldBreak);

    /// <summary>Servo power-down groan followed by heavy metallic chassis collapse thud.</summary>
    public void PlayUnitDeath() => _controller.Play(SfxCueId.UnitDeath);

    /// <summary>Deep sub-bass drop, heavy bulkhead hydraulic slam, and dark low brass horn drone.</summary>
    public void PlayHeroDeploy() => _controller.Play(SfxCueId.HeroDeploy);

    /// <summary>Gritty low-passed cinematic war-horn / industrial klaxon rumble.</summary>
    public void PlayWaveHorn() => _controller.Play(SfxCueId.WaveHorn);

    /// <summary>Heavy reactor seal power-down with understated dark-sci-fi low fifth bass swell.</summary>
    public void PlayActClear() => _controller.Play(SfxCueId.ActClear);

    /// <summary>Dry corrosive / thermal hiss and band-passed crackle burst.</summary>
    public void PlayStatusProc() => _controller.Play(SfxCueId.StatusProc);

    /// <summary>Heavy armored knockback collision thud with steel crunch and debris rumble.</summary>
    public void PlayKnockbackCollision() => _controller.Play(SfxCueId.KnockbackCollision);

    /// <summary>Crisp magnetic contactor snap with low-passed polarity flux reversal pulse.</summary>
    public void PlayPolarityShift() => _controller.Play(SfxCueId.PolarityShift);
}
