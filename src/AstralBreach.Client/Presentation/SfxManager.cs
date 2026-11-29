using System;
using System.Collections.Generic;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Physical-acoustics 16-bit PCM mono SFX synthesizer and voice-pooled player for dry, gritty sci-fi foley and weaponry.
/// Automatically loads drop-in <c>.ogg</c>/<c>.wav</c> overrides from <c>res://Assets/Audio/</c> when present,
/// enforces per-cue voice throttling to prevent combat clipping, and silently no-ops in headless mode.
/// </summary>
public sealed partial class SfxManager : Node
{
    private const int SampleRate = 44100;
    private const int VoicePoolSize = 12;
    private const double TwoPi = Math.PI * 2.0;
    private const string AudioOverrideDir = "res://Assets/Audio/";

    private enum SfxId
    {
        UiClick,
        CardSelect,
        Deploy,
        Promote,
        Attack,
        AbilityCast,
        Shield,
        Damage,
        Purchase,
        Victory,
        Defeat,
        CriticalHit,
        ShieldBreak,
        UnitDeath,
        HeroDeploy,
        WaveHorn,
        ActClear,
        StatusProc,
        KnockbackCollision,
        PolarityShift
    }

    private sealed record SfxEntry(AudioStream Stream, float VolumeDb, int CooldownMs);

    private readonly List<AudioStreamPlayer> _players = new(VoicePoolSize);
    private readonly Dictionary<SfxId, SfxEntry> _sfxBank = new();
    private readonly Dictionary<SfxId, long> _lastPlayMs = new();
    private uint _pitchRngState = 0x5EED1234u;
    private int _nextVoiceIndex;
    private bool _isHeadless;
    private bool _initialized;

    /// <summary>
    /// When <c>true</c>, all sound playback is suppressed without error.
    /// </summary>
    public bool Muted { get; set; }

    public override void _Ready()
    {
        EnsureInitialized();
    }

    /// <summary>18ms crisp tactile micro-switch click.</summary>
    public void PlayUiClick() => PlaySfx(SfxId.UiClick, 0.03f);

    /// <summary>42ms dry matte cardstock slide and edge snap.</summary>
    public void PlayCardSelect() => PlaySfx(SfxId.CardSelect, 0.04f);

    /// <summary>Heavy armored boot drop followed by pneumatic metallic latch lock.</summary>
    public void PlayDeploy() => PlaySfx(SfxId.Deploy, 0.04f);

    /// <summary>Blacksmith anvil / hydraulic lock strike with damped inharmonic steel ring and pressure vent hiss.</summary>
    public void PlayPromote() => PlaySfx(SfxId.Promote);

    /// <summary>Visceral kinetic rifle / railgun crack with ballistic muzzle punch and filtered tail.</summary>
    public void PlayAttack() => PlaySfx(SfxId.Attack, 0.08f);

    /// <summary>Heavy plasma / reactor discharge roar with saturated broadband crackle burst.</summary>
    public void PlayAbilityCast() => PlaySfx(SfxId.AbilityCast, 0.05f);

    /// <summary>Tight electromagnetic capacitor lock hum pulse with crisp mechanical relay click.</summary>
    public void PlayShield() => PlaySfx(SfxId.Shield, 0.04f);

    /// <summary>Dull heavy ballistic / armor impact thud with low-passed crunch noise.</summary>
    public void PlayDamage() => PlaySfx(SfxId.Damage, 0.08f);

    /// <summary>Heavy mechanical latch click followed by solid metal slug seating thud.</summary>
    public void PlayPurchase() => PlaySfx(SfxId.Purchase, 0.03f);

    /// <summary>Understated dark-sci-fi power-down lock with warm low fifth bass swell.</summary>
    public void PlayVictory() => PlaySfx(SfxId.Victory);

    /// <summary>Deep hollow sub-bass shutdown drone.</summary>
    public void PlayDefeat() => PlaySfx(SfxId.Defeat);

    /// <summary>Heavy anti-materiel cannon crack with deep sub-drop and crunching steel armor breach.</summary>
    public void PlayCriticalHit() => PlaySfx(SfxId.CriticalHit, 0.07f);

    /// <summary>Sharp dry ceramic / composite plate shatter with pressure blowoff hiss.</summary>
    public void PlayShieldBreak() => PlaySfx(SfxId.ShieldBreak, 0.06f);

    /// <summary>Servo power-down groan followed by heavy metallic chassis collapse thud.</summary>
    public void PlayUnitDeath() => PlaySfx(SfxId.UnitDeath, 0.06f);

    /// <summary>Deep sub-bass drop, heavy bulkhead hydraulic slam, and dark low brass horn drone.</summary>
    public void PlayHeroDeploy() => PlaySfx(SfxId.HeroDeploy);

    /// <summary>Gritty low-passed cinematic war-horn / industrial klaxon rumble.</summary>
    public void PlayWaveHorn() => PlaySfx(SfxId.WaveHorn);

    /// <summary>Heavy reactor seal power-down with understated dark-sci-fi low fifth bass swell.</summary>
    public void PlayActClear() => PlaySfx(SfxId.ActClear);

    /// <summary>Dry corrosive / thermal hiss and band-passed crackle burst.</summary>
    public void PlayStatusProc() => PlaySfx(SfxId.StatusProc, 0.08f);

    /// <summary>Heavy armored knockback collision thud with steel crunch and debris rumble.</summary>
    public void PlayKnockbackCollision() => PlaySfx(SfxId.KnockbackCollision, 0.08f);

    /// <summary>Crisp magnetic contactor snap with low-passed polarity flux reversal pulse.</summary>
    public void PlayPolarityShift() => PlaySfx(SfxId.PolarityShift, 0.05f);

    private void EnsureInitialized()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        _isHeadless = string.Equals(DisplayServer.GetName(), "headless", StringComparison.OrdinalIgnoreCase);

        if (_isHeadless)
        {
            return;
        }

        uint seed = (uint)(System.Environment.TickCount64 ^ 0x9E3779B9L);
        _pitchRngState = seed == 0u ? 0x5EED1234u : seed;

        for (int i = 0; i < VoicePoolSize; i++)
        {
            var player = new AudioStreamPlayer
            {
                Name = $"SfxVoice_{i}",
                VolumeDb = -9.0f
            };
            AddChild(player);
            _players.Add(player);
        }

        LoadOrBakeAllStreams();
    }

    private void PlaySfx(SfxId id, float pitchJitter = 0.0f)
    {
        if (Muted || _isHeadless)
        {
            return;
        }

        if (!_initialized)
        {
            EnsureInitialized();
        }

        if (_isHeadless || _players.Count == 0 || !_sfxBank.TryGetValue(id, out SfxEntry? entry))
        {
            return;
        }

        long nowMs = System.Environment.TickCount64;
        if (entry.CooldownMs > 0
            && _lastPlayMs.TryGetValue(id, out long lastMs)
            && (nowMs - lastMs) < entry.CooldownMs)
        {
            return;
        }

        _lastPlayMs[id] = nowMs;

        AudioStreamPlayer voice = AcquireVoice();
        voice.Stop();
        voice.Stream = entry.Stream;
        voice.VolumeDb = entry.VolumeDb;
        voice.PitchScale = pitchJitter > 0.0f
            ? (float)(1.0 + (NextWhiteNoise(ref _pitchRngState) * pitchJitter))
            : 1.0f;
        voice.Play();
    }

    private AudioStreamPlayer AcquireVoice()
    {
        for (int i = 0; i < _players.Count; i++)
        {
            int idx = (_nextVoiceIndex + i) % _players.Count;
            if (!_players[idx].Playing)
            {
                _nextVoiceIndex = (idx + 1) % _players.Count;
                return _players[idx];
            }
        }

        AudioStreamPlayer stolen = _players[_nextVoiceIndex];
        _nextVoiceIndex = (_nextVoiceIndex + 1) % _players.Count;
        return stolen;
    }

    private void LoadOrBakeAllStreams()
    {
        RegisterCue(SfxId.UiClick, -12.0f, 25, BakeUiClick);
        RegisterCue(SfxId.CardSelect, -11.0f, 35, BakeCardSelect);
        RegisterCue(SfxId.Deploy, -7.5f, 45, BakeDeploy);
        RegisterCue(SfxId.Promote, -7.0f, 80, BakePromote);
        RegisterCue(SfxId.Attack, -8.0f, 45, BakeAttack);
        RegisterCue(SfxId.AbilityCast, -7.5f, 65, BakeAbilityCast);
        RegisterCue(SfxId.Shield, -9.0f, 50, BakeShield);
        RegisterCue(SfxId.Damage, -8.0f, 45, BakeDamage);
        RegisterCue(SfxId.Purchase, -9.0f, 50, BakePurchase);
        RegisterCue(SfxId.Victory, -7.5f, 200, BakeVictory);
        RegisterCue(SfxId.Defeat, -7.5f, 200, BakeDefeat);
        RegisterCue(SfxId.CriticalHit, -6.5f, 55, BakeCriticalHit);
        RegisterCue(SfxId.ShieldBreak, -7.5f, 60, BakeShieldBreak);
        RegisterCue(SfxId.UnitDeath, -7.5f, 60, BakeUnitDeath);
        RegisterCue(SfxId.HeroDeploy, -6.5f, 120, BakeHeroDeploy);
        RegisterCue(SfxId.WaveHorn, -7.0f, 180, BakeWaveHorn);
        RegisterCue(SfxId.ActClear, -7.0f, 200, BakeActClear);
        RegisterCue(SfxId.StatusProc, -9.0f, 45, BakeStatusProc);
        RegisterCue(SfxId.KnockbackCollision, -7.5f, 50, BakeKnockbackCollision);
        RegisterCue(SfxId.PolarityShift, -8.5f, 50, BakePolarityShift);
    }

    private void RegisterCue(SfxId id, float volumeDb, int cooldownMs, Func<AudioStreamWav> synthesizer)
    {
        AudioStream stream = TryLoadOverrideStream(id) ?? synthesizer();
        _sfxBank[id] = new SfxEntry(stream, volumeDb, cooldownMs);
    }

    private static AudioStream? TryLoadOverrideStream(SfxId id)
    {
        string baseName = GetSnakeCaseName(id);
        string oggPath = $"{AudioOverrideDir}{baseName}.ogg";
        if (ResourceLoader.Exists(oggPath))
        {
            AudioStream? ogg = ResourceLoader.Load<AudioStream>(oggPath);
            if (ogg is not null)
            {
                return ogg;
            }
        }

        string wavPath = $"{AudioOverrideDir}{baseName}.wav";
        if (ResourceLoader.Exists(wavPath))
        {
            AudioStream? wav = ResourceLoader.Load<AudioStream>(wavPath);
            if (wav is not null)
            {
                return wav;
            }
        }

        return null;
    }

    private static string GetSnakeCaseName(SfxId id) => id switch
    {
        SfxId.UiClick => "ui_click",
        SfxId.CardSelect => "card_select",
        SfxId.Deploy => "deploy",
        SfxId.Promote => "promote",
        SfxId.Attack => "attack",
        SfxId.AbilityCast => "ability_cast",
        SfxId.Shield => "shield",
        SfxId.Damage => "damage",
        SfxId.Purchase => "purchase",
        SfxId.Victory => "victory",
        SfxId.Defeat => "defeat",
        SfxId.CriticalHit => "critical_hit",
        SfxId.ShieldBreak => "shield_break",
        SfxId.UnitDeath => "unit_death",
        SfxId.HeroDeploy => "hero_deploy",
        SfxId.WaveHorn => "wave_horn",
        SfxId.ActClear => "act_clear",
        SfxId.StatusProc => "status_proc",
        SfxId.KnockbackCollision => "knockback_collision",
        SfxId.PolarityShift => "polarity_shift",
        _ => "ui_click"
    };

    /// <summary>18ms crisp tactile micro-switch click (bandpass noise transient + tiny 160Hz mechanical tap).</summary>
    private static AudioStreamWav BakeUiClick()
    {
        return RenderMonoWav(0.018, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x10C4F1A3u;
            var bpClick = new SvfFilter();
            var bpRebound = new SvfFilter();
            double tapPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double raw = NextWhiteNoise(ref rng);
                double clickBand = bpClick.ProcessBandpass(raw, 2650.0, 1.7, dt);
                double clickEnv = Math.Exp(-t / 0.0022);

                double tapFreq = ExpSweep(165.0, 92.0, Math.Min(1.0, t / 0.010));
                tapPhase += TwoPi * tapFreq * dt;
                double tap = Math.Sin(tapPhase) * Math.Exp(-t / 0.0045) * 0.36;

                double rebound = 0.0;
                if (t >= 0.0055)
                {
                    double rt = t - 0.0055;
                    double rbBand = bpRebound.ProcessBandpass(raw, 3400.0, 2.0, dt);
                    rebound = rbBand * Math.Exp(-rt / 0.0016) * 0.24;
                }

                double sig = Math.Tanh((clickBand * clickEnv * 1.45) + tap + rebound);
                samples[n] = sig * EndFade(u, 0.22) * 0.72;
            }

            return samples;
        });
    }

    /// <summary>42ms dry matte cardstock slide/snap (sweeping high-passed friction noise, zero chime).</summary>
    private static AudioStreamWav BakeCardSelect()
    {
        return RenderMonoWav(0.042, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x29A7C51Du;
            var pink = new PinkNoiseState();
            var hpSweep = new OnePoleHighpass();
            var lpMatte = new OnePoleLowpass();
            var bpFlick = new SvfFilter();
            double flexPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double noise = (pink.Process(white) * 0.58) + (white * 0.42);

                double hpCutoff = ExpSweep(850.0, 2450.0, u);
                double slide = lpMatte.Process(hpSweep.Process(noise, hpCutoff, dt), 5600.0, dt);
                double slideEnv = SmoothWindow(u, 0.14, 0.55) * Math.Exp(-u * 1.6);

                double flick = 0.0;
                if (t >= 0.018)
                {
                    double ft = t - 0.018;
                    double edgeSnap = bpFlick.ProcessBandpass(white, 1850.0, 1.4, dt);
                    flick = edgeSnap * Math.Exp(-ft / 0.0045) * 0.52;

                    double flexFreq = ExpSweep(145.0, 78.0, Math.Min(1.0, ft / 0.014));
                    flexPhase += TwoPi * flexFreq * dt;
                    flick += Math.Sin(flexPhase) * Math.Exp(-ft / 0.0050) * 0.14;
                }

                samples[n] = ((slide * slideEnv * 0.85) + flick) * EndFade(u, 0.18) * 0.78;
            }

            return samples;
        });
    }

    /// <summary>Heavy armored boot drop (120Hz->36Hz saturated sub-thump) + 25ms metallic pneumatic latch clack at +45ms.</summary>
    private static AudioStreamWav BakeDeploy()
    {
        return RenderMonoWav(0.145, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x3D81B4E9u;
            var pink = new PinkNoiseState();
            var lpImpact = new OnePoleLowpass();
            var bpLatch = new SvfFilter();
            var hpAir = new OnePoleHighpass();

            double subPhase = 0.0;
            double m1 = 0.0;
            double m2 = 0.0;
            double m3 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Boot/armor drop sub-thump
                double subFreq = ExpSweep(120.0, 36.0, Math.Min(1.0, t / 0.055));
                subPhase += TwoPi * subFreq * dt;
                double subEnv = Math.Exp(-t / 0.036);
                double sub = Math.Tanh(Math.Sin(subPhase) * 2.2) * subEnv * 0.82;

                double grit = lpImpact.Process(pinkN, ExpSweep(520.0, 160.0, Math.Min(1.0, t / 0.050)), dt)
                            * Math.Exp(-t / 0.018) * 0.42;

                // Pneumatic metallic latch clack at +45ms (25ms core window)
                double latch = 0.0;
                if (t >= 0.045)
                {
                    double lt = t - 0.045;
                    double clackNoise = bpLatch.ProcessBandpass(white, 1680.0, 2.1, dt)
                                      * Math.Exp(-lt / 0.0065) * 0.65;

                    m1 += TwoPi * 490.0 * dt;
                    m2 += TwoPi * (490.0 * 2.756) * dt;
                    m3 += TwoPi * (490.0 * 5.404) * dt;
                    double steelClack = (Math.Sin(m1) * Math.Exp(-lt / 0.014) * 0.45
                                      + Math.Sin(m2) * Math.Exp(-lt / 0.0085) * 0.35
                                      + Math.Sin(m3) * Math.Exp(-lt / 0.0050) * 0.20) * 0.50;

                    double airVent = hpAir.Process(pinkN, 2300.0, dt) * Math.Exp(-lt / 0.020) * 0.16;
                    latch = Math.Tanh((clackNoise + steelClack) * 1.3) + airVent;
                }

                samples[n] = (sub + grit + latch) * EndFade(u, 0.12) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Heavy blacksmith anvil/hydraulic lock strike: low thump + inharmonic steel ring (320/883/1720Hz) + steam vent hiss.</summary>
    private static AudioStreamWav BakePromote()
    {
        return RenderMonoWav(0.215, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x4F2A91B7u;
            var pink = new PinkNoiseState();
            var bpStrike = new SvfFilter();
            var bpSteam = new SvfFilter();

            double thumpPhase = 0.0;
            double r1 = 0.0;
            double r2 = 0.0;
            double r3 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Hydraulic hammer thump
                double thumpFreq = ExpSweep(116.0, 36.0, Math.Min(1.0, t / 0.055));
                thumpPhase += TwoPi * thumpFreq * dt;
                double thump = Math.Tanh(Math.Sin(thumpPhase) * 2.3) * Math.Exp(-t / 0.036) * 0.78;

                // Crisp steel strike transient
                double strike = bpStrike.ProcessBandpass(white, 2450.0, 1.5, dt)
                              * Math.Exp(-t / 0.0045) * 0.72;

                // Inharmonic steel ring (320Hz / 883Hz / 1720Hz) with tight physical damping
                r1 += TwoPi * 320.0 * dt;
                r2 += TwoPi * 883.0 * dt;
                r3 += TwoPi * 1720.0 * dt;
                double steelRing = Math.Sin(r1) * Math.Exp(-t / 0.072) * 0.44
                                 + Math.Sin(r2) * Math.Exp(-t / 0.048) * 0.32
                                 + Math.Sin(r3) * Math.Exp(-t / 0.030) * 0.18;
                steelRing = Math.Tanh(steelRing * 1.45) * 0.65;

                // Brief pressure/steam vent hiss
                double steam = 0.0;
                if (t >= 0.045)
                {
                    double st = t - 0.045;
                    double su = st / 0.170;
                    double steamFreq = ExpSweep(2900.0, 1350.0, su);
                    double hiss = bpSteam.ProcessBandpass((pinkN * 0.6) + (white * 0.4), steamFreq, 1.1, dt);
                    double steamEnv = SmoothAttack(st, 0.012) * Math.Exp(-st / 0.058);
                    steam = hiss * steamEnv * 0.42;
                }

                samples[n] = (thump + strike + steelRing + steam) * EndFade(u, 0.12) * 0.86;
            }

            return samples;
        });
    }

    /// <summary>Visceral kinetic rifle/railgun crack: 4ms clipped broadband transient + 150Hz->42Hz ballistic punch + 30ms filtered gunshot tail.</summary>
    private static AudioStreamWav BakeAttack()
    {
        return RenderMonoWav(0.110, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x5A3E77C1u;
            var pink = new PinkNoiseState();
            var hpCrack = new OnePoleHighpass();
            var lpCrack = new OnePoleLowpass();
            var lpTail = new OnePoleLowpass();
            var bpBolt = new SvfFilter();

            double punchPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // 4ms razor-sharp clipped broadband transient
                double crackBand = lpCrack.Process(hpCrack.Process(white, 1150.0, dt), 7600.0, dt);
                double crackEnv = Math.Exp(-t / 0.0024);
                double crack = Math.Tanh(crackBand * 4.2) * crackEnv * 0.92;

                // 150Hz -> 42Hz ballistic punch
                double punchFreq = ExpSweep(150.0, 42.0, Math.Min(1.0, t / 0.032));
                punchPhase += TwoPi * punchFreq * dt;
                double punch = Math.Tanh(Math.Sin(punchPhase) * 2.5) * Math.Exp(-t / 0.022) * 0.78;

                // 30ms core filtered gunshot tail
                double tailNoise = (pinkN * 0.65) + (white * 0.35);
                double tailCut = ExpSweep(3600.0, 480.0, Math.Min(1.0, t / 0.065));
                double tail = lpTail.Process(tailNoise, tailCut, dt) * Math.Exp(-t / 0.025) * 0.68;

                // Subtle dry mechanical bolt snap
                double bolt = 0.0;
                if (t >= 0.016)
                {
                    double bt = t - 0.016;
                    bolt = bpBolt.ProcessBandpass(white, 2050.0, 2.2, dt) * Math.Exp(-bt / 0.0045) * 0.22;
                }

                samples[n] = Math.Tanh((crack + punch + tail + bolt) * 1.15) * EndFade(u, 0.14) * 0.90;
            }

            return samples;
        });
    }

    /// <summary>Heavy anti-materiel cannon crack + deep 95Hz->28Hz sub-drop + harsh band-limited metallic armor breach crunch (180ms).</summary>
    private static AudioStreamWav BakeCriticalHit()
    {
        return RenderMonoWav(0.180, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x6C19D4E3u;
            var pink = new PinkNoiseState();
            var hpCrack = new OnePoleHighpass();
            var lpCrack = new OnePoleLowpass();
            var bpCrunch = new SvfFilter();

            double subPhase = 0.0;
            double m1 = 0.0;
            double m2 = 0.0;
            double m3 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Anti-materiel shockwave crack
                double crackBand = lpCrack.Process(hpCrack.Process(white, 880.0, dt), 6800.0, dt);
                double crack = Math.Tanh(crackBand * 4.5) * Math.Exp(-t / 0.0048) * 0.92;

                // Deep 95Hz -> 28Hz sub-drop
                double subFreq = ExpSweep(95.0, 28.0, Math.Min(1.0, t / 0.115));
                subPhase += TwoPi * subFreq * dt;
                double subWave = Math.Sin(subPhase) + (0.28 * Math.Sin(subPhase * 2.0));
                double sub = Math.Tanh(subWave * 2.4) * Math.Exp(-t / 0.058) * 0.90;

                // Harsh band-limited metallic crunch + armor breach tearing
                double crunchCut = ExpSweep(1500.0, 520.0, u);
                double crunchNoise = bpCrunch.ProcessBandpass((white * 0.62) + (pinkN * 0.38), crunchCut, 1.7, dt);
                double crunchPulse = Math.Exp(-t / 0.044)
                                   + (t >= 0.018 ? 0.55 * Math.Exp(-(t - 0.018) / 0.022) : 0.0);
                double crunch = Math.Tanh(crunchNoise * 2.8) * crunchPulse * 0.56;

                // Damped inharmonic armor plate clang
                m1 += TwoPi * 285.0 * dt;
                m2 += TwoPi * (285.0 * 2.756) * dt;
                m3 += TwoPi * (285.0 * 5.404) * dt;
                double armorClang = (Math.Sin(m1) * Math.Exp(-t / 0.044) * 0.45
                                  + Math.Sin(m2) * Math.Exp(-t / 0.026) * 0.35
                                  + Math.Sin(m3) * Math.Exp(-t / 0.016) * 0.20) * 0.48;

                samples[n] = Math.Tanh((crack + sub + crunch + armorClang) * 1.18) * EndFade(u, 0.12) * 0.92;
            }

            return samples;
        });
    }

    /// <summary>Dull heavy ballistic/armor impact thud: low-passed crunch noise + 100Hz->38Hz muted thump (95ms).</summary>
    private static AudioStreamWav BakeDamage()
    {
        return RenderMonoWav(0.095, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x7E4B22A9u;
            var pink = new PinkNoiseState();
            var lpCrunch = new OnePoleLowpass();

            double thumpPhase = 0.0;
            double k1 = 0.0;
            double k2 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                double thumpFreq = ExpSweep(100.0, 38.0, Math.Min(1.0, t / 0.055));
                thumpPhase += TwoPi * thumpFreq * dt;
                double thump = Math.Tanh(Math.Sin(thumpPhase) * 2.1) * Math.Exp(-t / 0.028) * 0.82;

                double cut = ExpSweep(1250.0, 260.0, u);
                double crunch = lpCrunch.Process((pinkN * 0.65) + (white * 0.35), cut, dt)
                              * Math.Exp(-t / 0.024) * 0.72;

                // Ultra-short dull plate knock
                k1 += TwoPi * 305.0 * dt;
                k2 += TwoPi * (305.0 * 2.756) * dt;
                double knock = (Math.Sin(k1) * 0.6 + Math.Sin(k2) * 0.4) * Math.Exp(-t / 0.011) * 0.24;

                samples[n] = Math.Tanh((thump + crunch + knock) * 1.25) * EndFade(u, 0.15) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Tight electromagnetic capacitor lock: 90Hz->155Hz filtered hum pulse + crisp mechanical relay click (110ms, zero bell chime).</summary>
    private static AudioStreamWav BakeShield()
    {
        return RenderMonoWav(0.110, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x892D6F15u;
            var bpRelay = new SvfFilter();
            var lpHum = new SvfFilter();

            double humPhase = 0.0;
            double armPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);

                // Crisp mechanical relay click at onset
                double relayNoise = bpRelay.ProcessBandpass(white, 2150.0, 2.2, dt)
                                  * Math.Exp(-t / 0.0028) * 0.72;
                armPhase += TwoPi * ExpSweep(250.0, 115.0, Math.Min(1.0, t / 0.012)) * dt;
                double armature = Math.Sin(armPhase) * Math.Exp(-t / 0.0055) * 0.30;

                // Tight electromagnetic capacitor lock hum (90Hz -> 155Hz, low-passed)
                double hum = 0.0;
                if (t >= 0.005)
                {
                    double ht = t - 0.005;
                    double hu = ht / 0.105;
                    double freq = ExpSweep(90.0, 155.0, Math.Min(1.0, hu * 1.35));
                    humPhase += TwoPi * freq * dt;

                    double rawBuzz = (SawWave(humPhase) * 0.55) + (Math.Sin(humPhase) * 0.45);
                    double filteredBuzz = lpHum.ProcessLowpass(rawBuzz, ExpSweep(420.0, 740.0, hu), 1.1, dt);
                    double ripple = 0.88 + (0.12 * Math.Sin(TwoPi * 55.0 * ht));
                    double humEnv = SmoothAttack(ht, 0.007) * Math.Exp(-ht / 0.038);
                    hum = Math.Tanh(filteredBuzz * 1.75) * ripple * humEnv * 0.72;
                }

                samples[n] = (relayNoise + armature + hum) * EndFade(u, 0.14) * 0.84;
            }

            return samples;
        });
    }

    /// <summary>Sharp dry ceramic/plate shatter + pressure blowoff hiss (3 staggered micro-crack transients + band-passed air vent, 170ms).</summary>
    private static AudioStreamWav BakeShieldBreak()
    {
        return RenderMonoWav(0.170, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x91B3C4E7u;
            var pink = new PinkNoiseState();
            var bpCrack1 = new SvfFilter();
            var bpCrack2 = new SvfFilter();
            var bpCrack3 = new SvfFilter();
            var bpVent = new SvfFilter();

            double thudPhase = 0.0;
            double p1a = 0.0;
            double p1b = 0.0;
            double p2a = 0.0;
            double p2b = 0.0;
            double p3a = 0.0;
            double p3b = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Brief low ceramic plate collapse thud
                thudPhase += TwoPi * ExpSweep(112.0, 42.0, Math.Min(1.0, t / 0.045)) * dt;
                double thud = Math.Tanh(Math.Sin(thudPhase) * 1.8) * Math.Exp(-t / 0.019) * 0.44;

                // Crack 1 at 0ms
                double c1 = Math.Tanh(bpCrack1.ProcessBandpass(white, 3150.0, 1.9, dt) * 2.6)
                          * Math.Exp(-t / 0.0042) * 0.68;
                p1a += TwoPi * 690.0 * dt;
                p1b += TwoPi * (690.0 * 2.756) * dt;
                c1 += (Math.Sin(p1a) * 0.55 + Math.Sin(p1b) * 0.45) * Math.Exp(-t / 0.009) * 0.24;

                // Crack 2 at +22ms
                double c2 = 0.0;
                if (t >= 0.022)
                {
                    double t2 = t - 0.022;
                    c2 = Math.Tanh(bpCrack2.ProcessBandpass(white, 2450.0, 1.8, dt) * 2.5)
                       * Math.Exp(-t2 / 0.0052) * 0.60;
                    p2a += TwoPi * 535.0 * dt;
                    p2b += TwoPi * (535.0 * 2.756) * dt;
                    c2 += (Math.Sin(p2a) * 0.55 + Math.Sin(p2b) * 0.45) * Math.Exp(-t2 / 0.011) * 0.22;
                }

                // Crack 3 at +48ms
                double c3 = 0.0;
                if (t >= 0.048)
                {
                    double t3 = t - 0.048;
                    c3 = Math.Tanh(bpCrack3.ProcessBandpass(white, 1900.0, 1.7, dt) * 2.3)
                       * Math.Exp(-t3 / 0.0065) * 0.52;
                    p3a += TwoPi * 415.0 * dt;
                    p3b += TwoPi * (415.0 * 2.756) * dt;
                    c3 += (Math.Sin(p3a) * 0.55 + Math.Sin(p3b) * 0.45) * Math.Exp(-t3 / 0.013) * 0.18;
                }

                // Pressure blowoff air vent hiss
                double vent = 0.0;
                if (t >= 0.014)
                {
                    double vt = t - 0.014;
                    double vu = vt / 0.156;
                    double ventFreq = ExpSweep(2500.0, 920.0, vu);
                    double ventBand = bpVent.ProcessBandpass((pinkN * 0.55) + (white * 0.45), ventFreq, 1.0, dt);
                    vent = ventBand * SmoothAttack(vt, 0.010) * Math.Exp(-vt / 0.056) * 0.56;
                }

                samples[n] = Math.Tanh((thud + c1 + c2 + c3 + vent) * 1.15) * EndFade(u, 0.12) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Heavy plasma/reactor discharge: filtered low-mid roar (90Hz->260Hz) + saturated broadband crackle burst (220ms).</summary>
    private static AudioStreamWav BakeAbilityCast()
    {
        return RenderMonoWav(0.220, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xA47E319Bu;
            var pink = new PinkNoiseState();
            var lpRoar = new SvfFilter();
            var bpCrackle = new SvfFilter();

            double p1 = 0.0;
            double p2 = 0.0;
            double subPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Ignition sub-punch
                subPhase += TwoPi * ExpSweep(105.0, 40.0, Math.Min(1.0, t / 0.045)) * dt;
                double ignition = Math.Tanh(Math.Sin(subPhase) * 2.2) * Math.Exp(-t / 0.026) * 0.54;

                // Filtered low-mid reactor roar sweeping 90Hz -> 260Hz
                double roarFreq = ExpSweep(90.0, 260.0, Math.Pow(u, 0.85));
                p1 += TwoPi * roarFreq * dt;
                p2 += TwoPi * (roarFreq * 1.013) * dt;
                double rawRoar = (SawWave(p1) * 0.55) + (SawWave(p2) * 0.45);
                double roarCut = u < 0.45
                    ? ExpSweep(360.0, 1180.0, u / 0.45)
                    : ExpSweep(1180.0, 420.0, (u - 0.45) / 0.55);
                double roar = Math.Tanh(lpRoar.ProcessLowpass(rawRoar, roarCut, 1.25, dt) * 2.1);
                double roarEnv = SmoothAttack(t, 0.018) * Math.Exp(-u * 1.85);

                // Saturated broadband plasma crackle burst
                double spike = Math.Abs(white) > 0.78 ? white * 2.6 : white * 0.55;
                double crackleFreq = ExpSweep(1550.0, 720.0, u);
                double crackle = Math.Tanh(bpCrackle.ProcessBandpass((spike * 0.6) + (pinkN * 0.4), crackleFreq, 1.15, dt) * 2.2);
                double crackleEnv = SmoothWindow(u, 0.12, 0.48) * Math.Exp(-u * 1.9);

                samples[n] = ((ignition) + (roar * roarEnv * 0.68) + (crackle * crackleEnv * 0.58))
                           * EndFade(u, 0.14) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Servo power-down groan + heavy metallic chassis collapse thud (240ms).</summary>
    private static AudioStreamWav BakeUnitDeath()
    {
        return RenderMonoWav(0.240, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xB8D214F3u;
            var pink = new PinkNoiseState();
            var lpServo = new SvfFilter();
            var lpDebris = new OnePoleLowpass();

            double servoPhase = 0.0;
            double gearPhase = 0.0;
            double thudPhase = 0.0;
            double m1 = 0.0;
            double m2 = 0.0;
            double m3 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Servo power-down groan (240Hz -> 44Hz)
                double servoFreq = ExpSweep(240.0, 44.0, Math.Min(1.0, t / 0.185));
                servoPhase += TwoPi * servoFreq * dt;
                gearPhase += TwoPi * (servoFreq * 1.53) * dt;
                double rawServo = (SawWave(servoPhase) * 0.68) + (Math.Sin(gearPhase) * 0.32);
                double servoCut = ExpSweep(680.0, 170.0, u);
                double servo = Math.Tanh(lpServo.ProcessLowpass(rawServo, servoCut, 1.3, dt) * 1.8)
                             * SmoothAttack(t, 0.008) * Math.Exp(-t / 0.095) * 0.56;

                // Heavy metallic chassis collapse thud at +72ms
                double collapse = 0.0;
                if (t >= 0.072)
                {
                    double ct = t - 0.072;
                    double cu = ct / 0.168;
                    thudPhase += TwoPi * ExpSweep(98.0, 32.0, Math.Min(1.0, ct / 0.075)) * dt;
                    double sub = Math.Tanh(Math.Sin(thudPhase) * 2.3) * Math.Exp(-ct / 0.048) * 0.80;

                    double debris = lpDebris.Process((pinkN * 0.65) + (white * 0.35), ExpSweep(880.0, 220.0, cu), dt)
                                  * Math.Exp(-ct / 0.040) * 0.48;

                    m1 += TwoPi * 265.0 * dt;
                    m2 += TwoPi * (265.0 * 2.756) * dt;
                    m3 += TwoPi * (265.0 * 5.404) * dt;
                    double chassisClang = (Math.Sin(m1) * Math.Exp(-ct / 0.038) * 0.45
                                        + Math.Sin(m2) * Math.Exp(-ct / 0.022) * 0.35
                                        + Math.Sin(m3) * Math.Exp(-ct / 0.013) * 0.20) * 0.40;

                    collapse = sub + debris + chassisClang;
                }

                samples[n] = Math.Tanh((servo + collapse) * 1.12) * EndFade(u, 0.12) * 0.86;
            }

            return samples;
        });
    }

    /// <summary>Heavy mechanical latch + solid metal slug thud (90ms, zero coin chime).</summary>
    private static AudioStreamWav BakePurchase()
    {
        return RenderMonoWav(0.090, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xC3518E7Du;
            var pink = new PinkNoiseState();
            var bpLatch = new SvfFilter();
            var lpSeat = new OnePoleLowpass();

            double l1 = 0.0;
            double l2 = 0.0;
            double slugPhase = 0.0;
            double s1 = 0.0;
            double s2 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Heavy mechanical latch click (0ms)
                double latchSnap = bpLatch.ProcessBandpass(white, 1850.0, 2.0, dt)
                                 * Math.Exp(-t / 0.0042) * 0.68;
                l1 += TwoPi * 410.0 * dt;
                l2 += TwoPi * (410.0 * 2.756) * dt;
                double latchMetal = (Math.Sin(l1) * 0.55 + Math.Sin(l2) * 0.45)
                                  * Math.Exp(-t / 0.011) * 0.30;

                // Solid metal slug thud (+30ms)
                double slug = 0.0;
                if (t >= 0.030)
                {
                    double st = t - 0.030;
                    slugPhase += TwoPi * ExpSweep(118.0, 42.0, Math.Min(1.0, st / 0.035)) * dt;
                    double thud = Math.Tanh(Math.Sin(slugPhase) * 2.1) * Math.Exp(-st / 0.022) * 0.78;

                    s1 += TwoPi * 235.0 * dt;
                    s2 += TwoPi * (235.0 * 2.756) * dt;
                    double iron = (Math.Sin(s1) * 0.65 + Math.Sin(s2) * 0.35)
                                * Math.Exp(-st / 0.017) * 0.34;

                    double seatNoise = lpSeat.Process(pinkN, 640.0, dt) * Math.Exp(-st / 0.014) * 0.32;
                    slug = thud + iron + seatNoise;
                }

                samples[n] = Math.Tanh((latchSnap + latchMetal + slug) * 1.15) * EndFade(u, 0.14) * 0.84;
            }

            return samples;
        });
    }

    /// <summary>Deep sub-bass drop + heavy bulkhead hydraulic slam + dark low brass horn drone (380ms).</summary>
    private static AudioStreamWav BakeHeroDeploy()
    {
        return RenderMonoWav(0.380, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xD74F62C5u;
            var pink = new PinkNoiseState();
            var lpSlam = new OnePoleLowpass();
            var bpHiss = new SvfFilter();
            var lpBrass = new SvfFilter();

            double subPhase = 0.0;
            double m1 = 0.0;
            double m2 = 0.0;
            double m3 = 0.0;
            double h1 = 0.0;
            double h2 = 0.0;
            double h5 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Deep sub-bass drop
                double subFreq = ExpSweep(105.0, 28.0, Math.Min(1.0, t / 0.165));
                subPhase += TwoPi * subFreq * dt;
                double sub = Math.Tanh(Math.Sin(subPhase) * 2.3) * Math.Exp(-t / 0.088) * 0.82;

                // Heavy bulkhead hydraulic slam
                double slamNoise = lpSlam.Process((pinkN * 0.6) + (white * 0.4), ExpSweep(1050.0, 240.0, Math.Min(1.0, t / 0.12)), dt)
                                 * Math.Exp(-t / 0.036) * 0.62;
                m1 += TwoPi * 210.0 * dt;
                m2 += TwoPi * (210.0 * 2.756) * dt;
                m3 += TwoPi * (210.0 * 5.404) * dt;
                double bulkheadClang = (Math.Sin(m1) * Math.Exp(-t / 0.055) * 0.48
                                     + Math.Sin(m2) * Math.Exp(-t / 0.034) * 0.34
                                     + Math.Sin(m3) * Math.Exp(-t / 0.020) * 0.18) * 0.42;

                double hydraulicHiss = 0.0;
                if (t >= 0.042)
                {
                    double ht = t - 0.042;
                    hydraulicHiss = bpHiss.ProcessBandpass(pinkN, 1750.0, 1.1, dt)
                                  * SmoothAttack(ht, 0.010) * Math.Exp(-ht / 0.052) * 0.28;
                }

                // Dark low brass horn drone (C2 + detuned C2 + G2, heavily low-passed)
                double horn = 0.0;
                if (t >= 0.022)
                {
                    double bt = t - 0.022;
                    double bu = bt / 0.358;
                    double bend = 1.0 - (0.018 * Math.Exp(-bt / 0.045));
                    h1 += TwoPi * (65.41 * bend) * dt;
                    h2 += TwoPi * (65.92 * bend) * dt;
                    h5 += TwoPi * (98.00 * bend) * dt;

                    double rawBrass = (SawWave(h1) * 0.44) + (SawWave(h2) * 0.30) + (SawWave(h5) * 0.26);
                    double brassCut = bu < 0.35
                        ? ExpSweep(240.0, 440.0, bu / 0.35)
                        : ExpSweep(440.0, 195.0, (bu - 0.35) / 0.65);
                    double brassEnv = SmoothAttack(bt, 0.045) * Math.Exp(-bu * 1.15);
                    horn = Math.Tanh(lpBrass.ProcessLowpass(rawBrass, brassCut, 1.15, dt) * 1.95) * brassEnv * 0.66;
                }

                samples[n] = Math.Tanh((sub + slamNoise + bulkheadClang + hydraulicHiss + horn) * 1.08)
                           * EndFade(u, 0.12) * 0.90;
            }

            return samples;
        });
    }

    /// <summary>Gritty low-passed cinematic war-horn / industrial klaxon rumble (72Hz + 108Hz detuned saturated sawtooth, 480ms).</summary>
    private static AudioStreamWav BakeWaveHorn()
    {
        return RenderMonoWav(0.480, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xE19A45B3u;
            var pink = new PinkNoiseState();
            var lpHorn = new SvfFilter();
            var bpBreath = new SvfFilter();

            double p72a = 0.0;
            double p72b = 0.0;
            double p108a = 0.0;
            double p108b = 0.0;
            double pSub = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double pinkN = pink.Process(NextWhiteNoise(ref rng));

                // Subtle brass lip onset swell and tail sag
                double bend = (1.0 - (0.022 * Math.Exp(-u * 6.5))) * (1.0 - (0.015 * u * u));
                p72a += TwoPi * (72.0 * bend) * dt;
                p72b += TwoPi * (72.65 * bend) * dt;
                p108a += TwoPi * (108.0 * bend) * dt;
                p108b += TwoPi * (107.4 * bend) * dt;
                pSub += TwoPi * (36.0 * bend) * dt;

                double rawSaw = (SawWave(p72a) * 0.36)
                              + (SawWave(p72b) * 0.24)
                              + (SawWave(p108a) * 0.24)
                              + (SawWave(p108b) * 0.16);

                double cutoff = u < 0.32
                    ? ExpSweep(210.0, 560.0, u / 0.32)
                    : ExpSweep(560.0, 220.0, (u - 0.32) / 0.68);
                double horn = lpHorn.ProcessLowpass(rawSaw, cutoff, 1.25, dt);
                double breath = bpBreath.ProcessBandpass(pinkN, 360.0, 1.2, dt) * 0.14;
                double sub = Math.Sin(pSub) * 0.24;

                double env = SmoothAttack(t, 0.085) * EndFade(u, 0.26);
                samples[n] = Math.Tanh((horn + sub + breath) * 2.05) * env * 0.86;
            }

            return samples;
        });
    }

    /// <summary>Dry corrosive/thermal hiss (short band-passed crackle burst, 85ms).</summary>
    private static AudioStreamWav BakeStatusProc()
    {
        return RenderMonoWav(0.085, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0xF3219C6Bu;
            var pink = new PinkNoiseState();
            var bpHiss = new SvfFilter();
            var bpCrackle = new SvfFilter();

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                double hissFreq = ExpSweep(1750.0, 2950.0, u);
                double hiss = bpHiss.ProcessBandpass((white * 0.58) + (pinkN * 0.42), hissFreq, 1.5, dt);

                double impulse = Math.Abs(white) > 0.84 ? white * 3.0 : 0.0;
                double crackle = bpCrackle.ProcessBandpass(impulse, 3350.0, 1.8, dt);

                double env = SmoothAttack(t, 0.004) * Math.Exp(-t / 0.028);
                samples[n] = Math.Tanh((hiss * 0.85) + (crackle * 0.55)) * env * EndFade(u, 0.16) * 0.82;
            }

            return samples;
        });
    }

    /// <summary>Understated dark-sci-fi power-down + warm low fifth bass swell (360ms, zero arpeggio).</summary>
    private static AudioStreamWav BakeVictory()
    {
        return RenderMonoWav(0.360, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x1A6C8B4Fu;
            var pink = new PinkNoiseState();
            var bpRelay = new SvfFilter();
            var lpVent = new OnePoleLowpass();
            var lpBass = new SvfFilter();

            double pRoot = 0.0;
            double pFifth = 0.0;
            double pOct = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                // Understated mechanical power-down lock and exhale
                double relay = bpRelay.ProcessBandpass(white, 1450.0, 2.0, dt) * Math.Exp(-t / 0.004) * 0.34;
                double vent = lpVent.Process(pinkN, ExpSweep(1100.0, 280.0, Math.Min(1.0, t / 0.14)), dt)
                            * Math.Exp(-t / 0.045) * 0.22;

                // Warm low fifth bass swell (D2 + A2 + muted D3)
                double bass = 0.0;
                if (t >= 0.015)
                {
                    double bt = t - 0.015;
                    double bu = bt / 0.345;
                    pRoot += TwoPi * 73.42 * dt;
                    pFifth += TwoPi * 110.00 * dt;
                    pOct += TwoPi * 146.83 * dt;

                    double rawBass = (Math.Sin(pRoot) * 0.45)
                                   + (SawWave(pRoot) * 0.22)
                                   + (Math.Sin(pFifth) * 0.25)
                                   + (SawWave(pFifth) * 0.14)
                                   + (Math.Sin(pOct) * 0.12);
                    double bassCut = ExpSweep(360.0, 190.0, bu);
                    double bassEnv = SmoothAttack(bt, 0.080) * EndFade(bu, 0.36);
                    bass = Math.Tanh(lpBass.ProcessLowpass(rawBass, bassCut, 0.9, dt) * 1.45) * bassEnv * 0.80;
                }

                samples[n] = (relay + vent + bass) * EndFade(u, 0.10) * 0.86;
            }

            return samples;
        });
    }

    /// <summary>Heavy reactor seal power-down + deep warm low fifth bass swell (480ms, zero arpeggio).</summary>
    private static AudioStreamWav BakeActClear()
    {
        return RenderMonoWav(0.480, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x2B7D9C51u;
            var pink = new PinkNoiseState();
            var lpVent = new OnePoleLowpass();
            var lpBass = new SvfFilter();

            double sealPhase = 0.0;
            double pRoot = 0.0;
            double pRootDetune = 0.0;
            double pFifth = 0.0;
            double pOct = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double pinkN = pink.Process(NextWhiteNoise(ref rng));

                // Heavy reactor bulkhead seal thump + depressurization hiss
                sealPhase += TwoPi * ExpSweep(92.0, 30.0, Math.Min(1.0, t / 0.095)) * dt;
                double seal = Math.Tanh(Math.Sin(sealPhase) * 2.0) * Math.Exp(-t / 0.052) * 0.56;
                double vent = lpVent.Process(pinkN, ExpSweep(1350.0, 320.0, Math.Min(1.0, t / 0.16)), dt)
                            * SmoothAttack(t, 0.010) * Math.Exp(-t / 0.062) * 0.24;

                // Deep warm low fifth bass swell (C2 + detuned C2 + G2 + muted C3)
                double bass = 0.0;
                if (t >= 0.030)
                {
                    double bt = t - 0.030;
                    double bu = bt / 0.450;
                    pRoot += TwoPi * 65.41 * dt;
                    pRootDetune += TwoPi * 65.74 * dt;
                    pFifth += TwoPi * 98.00 * dt;
                    pOct += TwoPi * 130.81 * dt;

                    double rawBass = (Math.Sin(pRoot) * 0.40)
                                   + (SawWave(pRoot) * 0.22)
                                   + (SawWave(pRootDetune) * 0.14)
                                   + (Math.Sin(pFifth) * 0.24)
                                   + (SawWave(pFifth) * 0.14)
                                   + (Math.Sin(pOct) * 0.10);
                    double bassCut = ExpSweep(410.0, 185.0, bu);
                    double bassEnv = SmoothAttack(bt, 0.095) * EndFade(bu, 0.34);
                    bass = Math.Tanh(lpBass.ProcessLowpass(rawBass, bassCut, 0.95, dt) * 1.55) * bassEnv * 0.84;
                }

                samples[n] = Math.Tanh((seal + vent + bass) * 1.05) * EndFade(u, 0.10) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Deep hollow sub-bass shutdown drone (420ms).</summary>
    private static AudioStreamWav BakeDefeat()
    {
        return RenderMonoWav(0.420, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x3C8EAD63u;
            var pink = new PinkNoiseState();
            var lpDrone = new SvfFilter();
            var lpAir = new OnePoleLowpass();

            double mainPhase = 0.0;
            double subPhase = 0.0;
            double hollowPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double pinkN = pink.Process(NextWhiteNoise(ref rng));

                double mainFreq = ExpSweep(88.0, 34.0, u);
                double subFreq = ExpSweep(44.0, 26.0, u);
                double hollowFreq = ExpSweep(132.0, 50.0, u);

                mainPhase += TwoPi * mainFreq * dt;
                subPhase += TwoPi * subFreq * dt;
                hollowPhase += TwoPi * hollowFreq * dt;

                double rawDrone = (SawWave(mainPhase) * 0.42)
                                + (Math.Sin(mainPhase) * 0.36)
                                + (Math.Sin(subPhase) * 0.38)
                                + (Math.Sin(hollowPhase) * 0.18 * (1.0 - (u * 0.55)));
                double drone = lpDrone.ProcessLowpass(rawDrone, ExpSweep(320.0, 105.0, u), 1.0, dt);

                double air = lpAir.Process(pinkN, ExpSweep(280.0, 85.0, u), dt) * 0.22;
                double env = SmoothAttack(t, 0.040) * EndFade(u, 0.32);

                samples[n] = Math.Tanh((drone + air) * 1.55) * env * 0.86;
            }

            return samples;
        });
    }

    /// <summary>Heavy armored knockback collision slam with steel crunch and debris rumble (140ms).</summary>
    private static AudioStreamWav BakeKnockbackCollision()
    {
        return RenderMonoWav(0.140, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x4D9FBE75u;
            var pink = new PinkNoiseState();
            var lpDebris = new OnePoleLowpass();
            var bpCrunch = new SvfFilter();

            double subPhase = 0.0;
            double m1 = 0.0;
            double m2 = 0.0;
            double m3 = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);
                double pinkN = pink.Process(white);

                subPhase += TwoPi * ExpSweep(112.0, 34.0, Math.Min(1.0, t / 0.070)) * dt;
                double sub = Math.Tanh(Math.Sin(subPhase) * 2.3) * Math.Exp(-t / 0.044) * 0.84;

                double crunch = Math.Tanh(bpCrunch.ProcessBandpass(white, ExpSweep(1250.0, 420.0, u), 1.5, dt) * 2.2)
                              * Math.Exp(-t / 0.026) * 0.52;
                double debris = lpDebris.Process(pinkN, ExpSweep(900.0, 220.0, u), dt)
                              * Math.Exp(-t / 0.042) * 0.44;

                m1 += TwoPi * 245.0 * dt;
                m2 += TwoPi * (245.0 * 2.756) * dt;
                m3 += TwoPi * (245.0 * 5.404) * dt;
                double steel = (Math.Sin(m1) * Math.Exp(-t / 0.040) * 0.45
                             + Math.Sin(m2) * Math.Exp(-t / 0.024) * 0.35
                             + Math.Sin(m3) * Math.Exp(-t / 0.014) * 0.20) * 0.42;

                samples[n] = Math.Tanh((sub + crunch + debris + steel) * 1.15) * EndFade(u, 0.14) * 0.88;
            }

            return samples;
        });
    }

    /// <summary>Crisp magnetic contactor snap with low-passed polarity flux reversal pulse (125ms).</summary>
    private static AudioStreamWav BakePolarityShift()
    {
        return RenderMonoWav(0.125, (count, dt) =>
        {
            var samples = new double[count];
            uint rng = 0x5EA0CF87u;
            var bpSnap = new SvfFilter();
            var bpArc = new SvfFilter();
            var lpFlux = new SvfFilter();

            double fluxPhase = 0.0;

            for (int n = 0; n < count; n++)
            {
                double t = n * dt;
                double u = (double)n / (count - 1);

                double white = NextWhiteNoise(ref rng);

                double snap = bpSnap.ProcessBandpass(white, 1780.0, 2.2, dt) * Math.Exp(-t / 0.0032) * 0.70;

                // Polarity dip then snap-back flux curve (140Hz -> 78Hz -> 128Hz)
                double fluxFreq = u < 0.45
                    ? ExpSweep(140.0, 78.0, u / 0.45)
                    : ExpSweep(78.0, 128.0, (u - 0.45) / 0.55);
                fluxPhase += TwoPi * fluxFreq * dt;
                double rawFlux = (SawWave(fluxPhase) * 0.58) + (Math.Sin(fluxPhase) * 0.42);
                double flux = Math.Tanh(lpFlux.ProcessLowpass(rawFlux, 480.0, 1.2, dt) * 1.9)
                            * SmoothAttack(t, 0.006) * Math.Exp(-t / 0.045) * 0.72;

                double arc = bpArc.ProcessBandpass(white, 2250.0, 1.6, dt)
                           * SmoothAttack(t, 0.008) * Math.Exp(-t / 0.018) * 0.30;

                samples[n] = (snap + flux + arc) * EndFade(u, 0.15) * 0.84;
            }

            return samples;
        });
    }

    private static AudioStreamWav RenderMonoWav(double durationSeconds, Func<int, double, double[]> generator)
    {
        int sampleCount = Math.Max(64, (int)Math.Round(durationSeconds * SampleRate));
        double dt = 1.0 / SampleRate;
        double[] samples = generator(sampleCount, dt);

        // Gentle DC-blocking filter (~22Hz) + tiny clickless boundary ramps
        double prevIn = 0.0;
        double prevOut = 0.0;
        int fadeInSamples = Math.Min(14, sampleCount / 8); // ~0.3ms keeps gunshots & clicks razor-sharp without DC click
        int fadeOutSamples = Math.Min(110, sampleCount / 5);

        var pcm = new byte[sampleCount * 2];
        for (int i = 0; i < sampleCount; i++)
        {
            double x = samples[i];
            double dcBlocked = x - prevIn + (0.9968 * prevOut);
            prevIn = x;
            prevOut = dcBlocked;

            double edgeGain = 1.0;
            if (i < fadeInSamples)
            {
                edgeGain = (double)i / fadeInSamples;
            }
            else if (i >= sampleCount - fadeOutSamples)
            {
                double remain = (double)(sampleCount - 1 - i) / Math.Max(1, fadeOutSamples);
                edgeGain = 0.5 - (0.5 * Math.Cos(Math.PI * remain));
            }

            double clamped = Math.Clamp(Math.Tanh(dcBlocked * edgeGain), -1.0, 1.0);
            short value = (short)Math.Round(clamped * short.MaxValue);
            int offset = i * 2;
            pcm[offset] = (byte)(value & 0xFF);
            pcm[offset + 1] = (byte)((value >> 8) & 0xFF);
        }

        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = SampleRate,
            Stereo = false,
            Data = pcm
        };
    }

    private static double ExpSweep(double startHz, double endHz, double u)
    {
        double clamped = Math.Clamp(u, 0.0, 1.0);
        return startHz * Math.Pow(endHz / startHz, clamped);
    }

    private static double SawWave(double phase)
    {
        double cycles = phase / TwoPi;
        return (2.0 * (cycles - Math.Floor(cycles + 0.5)));
    }

    private static double SmoothAttack(double t, double attackSeconds)
    {
        if (attackSeconds <= 0.0 || t >= attackSeconds)
        {
            return 1.0;
        }

        double x = Math.Clamp(t / attackSeconds, 0.0, 1.0);
        return 0.5 - (0.5 * Math.Cos(Math.PI * x));
    }

    private static double SmoothWindow(double u, double riseEnd, double fallStart)
    {
        double t = Math.Clamp(u, 0.0, 1.0);
        if (t < riseEnd)
        {
            double x = t / Math.Max(1e-5, riseEnd);
            return 0.5 - (0.5 * Math.Cos(Math.PI * x));
        }

        if (t > fallStart)
        {
            double x = (t - fallStart) / Math.Max(1e-5, 1.0 - fallStart);
            return 0.5 + (0.5 * Math.Cos(Math.PI * x));
        }

        return 1.0;
    }

    private static double EndFade(double u, double tailFrac)
    {
        double start = 1.0 - Math.Clamp(tailFrac, 0.01, 0.5);
        if (u <= start)
        {
            return 1.0;
        }

        double x = (u - start) / (1.0 - start);
        return 0.5 + (0.5 * Math.Cos(Math.PI * x));
    }

    private static double NextWhiteNoise(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return ((state / (double)uint.MaxValue) * 2.0) - 1.0;
    }

    private struct OnePoleLowpass
    {
        private double _y;

        public double Process(double input, double cutoffHz, double dt)
        {
            double clampedHz = Math.Clamp(cutoffHz, 20.0, SampleRate * 0.45);
            double alpha = 1.0 - Math.Exp(-TwoPi * clampedHz * dt);
            _y += alpha * (input - _y);
            return _y;
        }
    }

    private struct OnePoleHighpass
    {
        private double _y;
        private double _prevInput;

        public double Process(double input, double cutoffHz, double dt)
        {
            double clampedHz = Math.Clamp(cutoffHz, 20.0, SampleRate * 0.45);
            double alpha = 1.0 / (1.0 + (TwoPi * clampedHz * dt));
            _y = alpha * (_y + input - _prevInput);
            _prevInput = input;
            return _y;
        }
    }

    /// <summary>Zero-delay-feedback (trapezoidal) state-variable filter for stable dynamic LP/BP/HP shaping.</summary>
    private struct SvfFilter
    {
        private double _ic1eq;
        private double _ic2eq;

        public double ProcessLowpass(double input, double cutoffHz, double q, double dt)
        {
            Step(input, cutoffHz, q, dt, out double low, out _);
            return low;
        }

        public double ProcessBandpass(double input, double cutoffHz, double q, double dt)
        {
            Step(input, cutoffHz, q, dt, out _, out double band);
            return band;
        }

        private void Step(double input, double cutoffHz, double q, double dt, out double low, out double band)
        {
            double clampedHz = Math.Clamp(cutoffHz, 20.0, SampleRate * 0.45);
            double g = Math.Tan(Math.PI * clampedHz * dt);
            double k = 1.0 / Math.Max(0.5, q);
            double a1 = 1.0 / (1.0 + (g * (g + k)));
            double a2 = g * a1;
            double a3 = g * a2;

            double v3 = input - _ic2eq;
            double v1 = (a1 * _ic1eq) + (a2 * v3);
            double v2 = _ic2eq + (a2 * _ic1eq) + (a3 * v3);

            _ic1eq = (2.0 * v1) - _ic1eq;
            _ic2eq = (2.0 * v2) - _ic2eq;

            band = v1;
            low = v2;
        }
    }

    /// <summary>Paul Kellet 3-pole economy pink noise shaper for natural dry friction, rubble, and air-vent acoustics.</summary>
    private struct PinkNoiseState
    {
        private double _b0;
        private double _b1;
        private double _b2;

        public double Process(double white)
        {
            _b0 = (0.99765 * _b0) + (white * 0.0990460);
            _b1 = (0.96300 * _b1) + (white * 0.2965164);
            _b2 = (0.57000 * _b2) + (white * 1.0526913);
            return (_b0 + _b1 + _b2 + (white * 0.1848)) * 0.24;
        }
    }
}
