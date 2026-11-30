using AstralBreach.Audio.Dsp;

namespace AstralBreach.Audio.Synthesis;

/// <summary>Tiny clickless boundary ramps: a linear fade-in over the first samples and a raised-cosine fade-out over the last.</summary>
internal sealed class EdgeRamp
{
    private readonly int _sampleCount;
    private readonly int _fadeInSamples;
    private readonly int _fadeOutSamples;

    public EdgeRamp(int sampleCount)
    {
        _sampleCount = sampleCount;
        _fadeInSamples = Math.Min(14, sampleCount / 8); // ~0.3ms keeps gunshots & clicks razor-sharp without DC click
        _fadeOutSamples = Math.Min(110, sampleCount / 5);
    }

    public double GainAt(int index)
    {
        if (index < _fadeInSamples)
        {
            return (double)index / _fadeInSamples;
        }

        if (index >= _sampleCount - _fadeOutSamples)
        {
            double remain = (double)(_sampleCount - 1 - index) / Math.Max(1, _fadeOutSamples);
            return RaisedCosine.Rise(remain);
        }

        return 1.0;
    }
}
