using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Deep hollow sub-bass shutdown drone (420ms).</summary>
internal sealed class DefeatRecipe : ISfxRecipe
{
    private readonly WhiteNoise _white = new(0x3C8EAD63u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _lpDrone = new();
    private readonly OnePoleLowpass _lpAir = new();
    private readonly Oscillator _main = new();
    private readonly Oscillator _sub = new();
    private readonly Oscillator _hollow = new();

    public double DurationSeconds => 0.420;

    public double NextSample(SampleTime time)
    {
        double u = time.Progress;
        double pinkN = _pink.Process(_white.Next());

        _main.Advance(Sweep.Exponential(88.0, 34.0, u));
        _sub.Advance(Sweep.Exponential(44.0, 26.0, u));
        _hollow.Advance(Sweep.Exponential(132.0, 50.0, u));

        double rawDrone = (_main.Saw * 0.42)
                        + (_main.Sine * 0.36)
                        + (_sub.Sine * 0.38)
                        + (_hollow.Sine * 0.18 * (1.0 - (u * 0.55)));
        double drone = _lpDrone.Lowpass(rawDrone, Sweep.Exponential(320.0, 105.0, u), 1.0);

        double air = _lpAir.Process(pinkN, Sweep.Exponential(280.0, 85.0, u)) * 0.22;
        double env = Envelope.Attack(time.Seconds, 0.040) * Envelope.EndFade(u, 0.32);

        return Math.Tanh((drone + air) * 1.55) * env * 0.86;
    }
}
