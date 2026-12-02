using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Servo power-down groan + heavy metallic chassis collapse thud (240ms).</summary>
internal sealed class UnitDeathRecipe : ISfxRecipe
{
    private const double CollapseOnsetSeconds = 0.072;

    private readonly WhiteNoise _white = new(0xB8D214F3u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _lpServo = new();
    private readonly OnePoleLowpass _lpDebris = new();
    private readonly Oscillator _servo = new();
    private readonly Oscillator _gear = new();
    private readonly Thump _collapseThud = new(98.0, 32.0, sweepSeconds: 0.075, drive: 2.3, decaySeconds: 0.048, gain: 0.80);
    private readonly ModalRing _chassisClang = ModalRing.Plate(265.0, decaySeconds: (0.038, 0.022, 0.013), weights: (0.45, 0.35, 0.20));

    public double DurationSeconds => 0.240;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double servo = Servo(t, u);
        double collapse = Collapse(white, pinkN, t);
        return Math.Tanh((servo + collapse) * 1.12) * Envelope.EndFade(u, 0.12) * 0.86;
    }

    /// <summary>Servo power-down groan (240Hz -> 44Hz).</summary>
    private double Servo(double t, double u)
    {
        double servoFreq = Sweep.OverTime(240.0, 44.0, t, 0.185);
        _servo.Advance(servoFreq);
        _gear.Advance(servoFreq * 1.53);
        double rawServo = (_servo.Saw * 0.68) + (_gear.Sine * 0.32);
        double servoCut = Sweep.Exponential(680.0, 170.0, u);
        return Math.Tanh(_lpServo.Lowpass(rawServo, servoCut, 1.3) * 1.8)
             * Envelope.Attack(t, 0.008) * Envelope.Decay(t, 0.095) * 0.56;
    }

    /// <summary>Heavy metallic chassis collapse thud at +72ms.</summary>
    private double Collapse(double white, double pinkN, double t)
    {
        if (t < CollapseOnsetSeconds)
        {
            return 0.0;
        }

        double ct = t - CollapseOnsetSeconds;
        double cu = ct / 0.168;
        double sub = _collapseThud.Next(ct);
        double debris = _lpDebris.Process((pinkN * 0.65) + (white * 0.35), Sweep.Exponential(880.0, 220.0, cu))
                      * Envelope.Decay(ct, 0.040) * 0.48;
        double chassisClang = _chassisClang.Next(ct) * 0.40;
        return sub + debris + chassisClang;
    }
}
