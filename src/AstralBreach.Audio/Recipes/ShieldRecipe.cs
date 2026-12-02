using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Tight electromagnetic capacitor lock: 90Hz->155Hz filtered hum pulse + crisp mechanical relay click (110ms, zero bell chime).</summary>
internal sealed class ShieldRecipe : ISfxRecipe
{
    private const double HumOnsetSeconds = 0.005;

    private readonly WhiteNoise _white = new(0x892D6F15u);
    private readonly StateVariableFilter _bpRelay = new();
    private readonly StateVariableFilter _lpHum = new();
    private readonly Oscillator _hum = new();
    private readonly Tap _armature = new(250.0, 115.0, sweepSeconds: 0.012, decaySeconds: 0.0055, gain: 0.30);

    public double DurationSeconds => 0.110;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();

        // Crisp mechanical relay click at onset
        double relayNoise = _bpRelay.Bandpass(white, 2150.0, 2.2)
                          * Envelope.Decay(t, 0.0028) * 0.72;
        double armature = _armature.Next(t);

        double hum = Hum(t);
        return (relayNoise + armature + hum) * Envelope.EndFade(time.Progress, 0.14) * 0.84;
    }

    /// <summary>Tight electromagnetic capacitor lock hum (90Hz -> 155Hz, low-passed).</summary>
    private double Hum(double t)
    {
        if (t < HumOnsetSeconds)
        {
            return 0.0;
        }

        double ht = t - HumOnsetSeconds;
        double hu = ht / 0.105;
        double freq = Sweep.Exponential(90.0, 155.0, Math.Min(1.0, hu * 1.35));
        _hum.Advance(freq);

        double rawBuzz = (_hum.Saw * 0.55) + (_hum.Sine * 0.45);
        double filteredBuzz = _lpHum.Lowpass(rawBuzz, Sweep.Exponential(420.0, 740.0, hu), 1.1);
        double ripple = 0.88 + (0.12 * Math.Sin(Waveform.TwoPi * 55.0 * ht));
        double humEnv = Envelope.Attack(ht, 0.007) * Envelope.Decay(ht, 0.038);
        return Math.Tanh(filteredBuzz * 1.75) * ripple * humEnv * 0.72;
    }
}
