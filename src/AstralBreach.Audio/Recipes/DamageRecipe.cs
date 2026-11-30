using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Dull heavy ballistic/armor impact thud: low-passed crunch noise + 100Hz->38Hz muted thump (95ms).</summary>
internal sealed class DamageRecipe : ISfxRecipe
{
    private readonly WhiteNoise _white = new(0x7E4B22A9u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpCrunch = new();
    private readonly Thump _thump = new(100.0, 38.0, sweepSeconds: 0.055, drive: 2.1, decaySeconds: 0.028, gain: 0.82);

    // Ultra-short dull plate knock
    private readonly PlateKnock _knock = new(305.0, fundamentalWeight: 0.6, overtoneWeight: 0.4, decaySeconds: 0.011, gain: 0.24);

    public double DurationSeconds => 0.095;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double thump = _thump.Next(t);

        double cut = Sweep.Exponential(1250.0, 260.0, u);
        double crunch = _lpCrunch.Process((pinkN * 0.65) + (white * 0.35), cut)
                      * Envelope.Decay(t, 0.024) * 0.72;

        double knock = _knock.Next(t);
        return Math.Tanh((thump + crunch + knock) * 1.25) * Envelope.EndFade(u, 0.15) * 0.88;
    }
}
