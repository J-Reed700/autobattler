using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Dry corrosive/thermal hiss (short band-passed crackle burst, 85ms).</summary>
internal sealed class StatusProcRecipe : ISfxRecipe
{
    private readonly WhiteNoise _white = new(0xF3219C6Bu);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpHiss = new();
    private readonly StateVariableFilter _bpCrackle = new();

    public double DurationSeconds => 0.085;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double hissFreq = Sweep.Exponential(1750.0, 2950.0, u);
        double hiss = _bpHiss.Bandpass((white * 0.58) + (pinkN * 0.42), hissFreq, 1.5);

        double impulse = Math.Abs(white) > 0.84 ? white * 3.0 : 0.0;
        double crackle = _bpCrackle.Bandpass(impulse, 3350.0, 1.8);

        double env = Envelope.Attack(t, 0.004) * Envelope.Decay(t, 0.028);
        return Math.Tanh((hiss * 0.85) + (crackle * 0.55)) * env * Envelope.EndFade(u, 0.16) * 0.82;
    }
}
