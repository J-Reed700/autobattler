using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy armored knockback collision slam with steel crunch and debris rumble (140ms).</summary>
internal sealed class KnockbackCollisionRecipe : ISfxRecipe
{
    private readonly WhiteNoise _white = new(0x4D9FBE75u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpDebris = new();
    private readonly StateVariableFilter _bpCrunch = new();
    private readonly Thump _sub = new(112.0, 34.0, sweepSeconds: 0.070, drive: 2.3, decaySeconds: 0.044, gain: 0.84);
    private readonly ModalRing _steel = ModalRing.Plate(245.0, decaySeconds: (0.040, 0.024, 0.014), weights: (0.45, 0.35, 0.20));

    public double DurationSeconds => 0.140;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double sub = _sub.Next(t);
        double crunch = Math.Tanh(_bpCrunch.Bandpass(white, Sweep.Exponential(1250.0, 420.0, u), 1.5) * 2.2)
                      * Envelope.Decay(t, 0.026) * 0.52;
        double debris = _lpDebris.Process(pinkN, Sweep.Exponential(900.0, 220.0, u))
                      * Envelope.Decay(t, 0.042) * 0.44;
        double steel = _steel.Next(t) * 0.42;

        return Math.Tanh((sub + crunch + debris + steel) * 1.15) * Envelope.EndFade(u, 0.14) * 0.88;
    }
}
