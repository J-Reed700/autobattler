namespace AstralBreach.Audio.Dsp;

/// <summary>
/// Xorshift32 white noise in [-1, 1]. Each cue seeds its own generator, so every bake of a cue is identical.
/// </summary>
public sealed class WhiteNoise
{
    private uint _state;

    public WhiteNoise(uint seed)
    {
        if (seed == 0u)
        {
            throw new ArgumentOutOfRangeException(nameof(seed), "Xorshift never leaves an all-zero state; the seed must be non-zero.");
        }

        _state = seed;
    }

    /// <summary>Advances the generator and returns its next value.</summary>
    public double Next()
    {
        _state ^= _state << 13;
        _state ^= _state >> 17;
        _state ^= _state << 5;
        return ((_state / (double)uint.MaxValue) * 2.0) - 1.0;
    }
}
