using AstralBreach.Audio.Dsp;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// Random per-play pitch variation. It is seeded from the clock: unlike the synthesis, it has no reason to repeat
/// from one session to the next.
/// </summary>
public sealed class SfxPitchJitter
{
    private const long SeedMix = 0x9E3779B9L;

    // Xorshift never leaves an all-zero state, so a clock value that mixes to zero uses this seed instead.
    private const uint ZeroSeedFallback = 0x5EED1234u;

    private readonly WhiteNoise _noise;

    private SfxPitchJitter(uint seed) => _noise = new WhiteNoise(seed);

    public static SfxPitchJitter SeededFrom(long tickCountMs)
    {
        uint seed = (uint)(tickCountMs ^ SeedMix);
        return new SfxPitchJitter(seed == 0u ? ZeroSeedFallback : seed);
    }

    /// <summary>
    /// The pitch scale for one play: exactly 1 when <paramref name="jitter"/> is 0, otherwise a uniform draw in
    /// [1 - jitter, 1 + jitter]. Only a jittered play advances the generator.
    /// </summary>
    public float NextScale(float jitter)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(jitter);
        return jitter > 0.0f ? (float)(1.0 + (_noise.Next() * jitter)) : 1.0f;
    }
}
