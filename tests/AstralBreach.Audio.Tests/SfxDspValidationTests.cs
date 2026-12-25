using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Tests;

/// <summary>Verifies DSP helpers and renderer reject invalid arguments loudly instead of silently clamping.</summary>
public sealed class SfxDspValidationTests
{
    [Fact]
    public void EnvelopeRejectsInvalidParameters()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.Attack(0.0, -0.01));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.Attack(0.0, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.Window(0.5, 0.0, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.Window(0.5, 0.6, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.Window(0.5, 0.2, 1.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.EndFade(0.5, 0.005));
        Assert.Throws<ArgumentOutOfRangeException>(() => Envelope.EndFade(0.5, 0.6));
    }

    [Fact]
    public void StateVariableFilterRejectsInvalidQ()
    {
        var filter = new StateVariableFilter();
        Assert.Throws<ArgumentOutOfRangeException>(() => filter.Lowpass(0.5, 440.0, 0.2));
        Assert.Throws<ArgumentOutOfRangeException>(() => filter.Bandpass(0.5, 440.0, double.NaN));
    }

    [Fact]
    public void SweepsRejectNonPositiveOrNonFiniteParameters()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Sweep.Exponential(0.0, 440.0, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Sweep.Exponential(220.0, -10.0, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Sweep.OverTime(220.0, 440.0, 0.1, 0.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoStageSweep(0.0, 200.0, 400.0, 0.5, 0.5).At(0.2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoStageSweep(100.0, 200.0, 400.0, 0.0, 0.5).At(0.2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoStageSweep(100.0, 200.0, 400.0, 0.5, 0.0).At(0.2));
    }

    [Fact]
    public void SfxRendererRejectsInvalidDurations()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SfxRenderer.Render(() => new StubRecipe(0.0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SfxRenderer.Render(() => new StubRecipe(-0.1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SfxRenderer.Render(() => new StubRecipe(double.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SfxRenderer.Render(() => new StubRecipe(0.0001)));
    }

    private sealed class StubRecipe(double durationSeconds) : ISfxRecipe
    {
        public double DurationSeconds => durationSeconds;

        public double NextSample(SampleTime time) => 0.0;
    }
}
