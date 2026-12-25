using System.Collections.Immutable;
using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class SfxPitchJitterTests
{
    /// <summary>The clock reading the characterization below is seeded from.</summary>
    public const long CharacterizedTick = 123_456_789;

    // SeededFrom mixes the clock with this constant, so passing it yields a zero seed and passing it XOR a seed
    // yields that seed.
    private const long SeedMix = 0x9E3779B9L;

    /// <summary>
    /// The first plays' pitch scales at 8% jitter from <see cref="CharacterizedTick"/>, computed outside .NET from the
    /// formula SfxManager has always played with: seed = (uint)(tick ^ 0x9E3779B9), one xorshift32 step (13, 17, 5)
    /// per play, and scale = (float)(1 + (2 * state / uint.MaxValue - 1) * jitter). A sign flip, a narrower range
    /// or a second draw per play each change these values.
    /// </summary>
    public static ImmutableArray<float> ExpectedScalesAt8Percent { get; } =
        [1.07054532f, 0.9833588f, 0.950769365f, 1.06137133f, 0.977086127f, 0.94132489f];

    /// <summary>The same draws at 4% jitter: the jitter scales the deviation and nothing else.</summary>
    private static ImmutableArray<float> ExpectedScalesAt4Percent { get; } =
        [1.0352726f, 0.99167937f, 0.975384712f, 1.03068566f, 0.988543034f, 0.970662475f];

    [Fact]
    public void JitteredScalesFollowTheRecordedSequence()
    {
        SfxPitchJitter jitter = SfxPitchJitter.SeededFrom(CharacterizedTick);

        float[] scales = [.. ExpectedScalesAt8Percent.Select(_ => jitter.NextScale(0.08f))];

        Assert.Equal(ExpectedScalesAt8Percent, scales);
    }

    [Fact]
    public void EachJitteredCallAdvancesTheNoiseExactlyOnceWhateverTheJitter()
    {
        SfxPitchJitter jitter = SfxPitchJitter.SeededFrom(CharacterizedTick);

        float[] scales =
        [
            jitter.NextScale(0.08f),
            jitter.NextScale(0.04f),
            jitter.NextScale(0.08f),
            jitter.NextScale(0.04f),
        ];

        Assert.Equal(
            [ExpectedScalesAt8Percent[0], ExpectedScalesAt4Percent[1], ExpectedScalesAt8Percent[2], ExpectedScalesAt4Percent[3]],
            scales);
    }

    [Fact]
    public void NoJitterPlaysAtExactlyTheRecordedPitch()
    {
        SfxPitchJitter jitter = SfxPitchJitter.SeededFrom(CharacterizedTick);

        Assert.Equal(1.0f, jitter.NextScale(0.0f));
    }

    [Fact]
    public void AnUnjitteredPlayDoesNotAdvanceTheNoise()
    {
        SfxPitchJitter jitter = SfxPitchJitter.SeededFrom(CharacterizedTick);

        jitter.NextScale(0.0f);
        jitter.NextScale(0.0f);

        Assert.Equal(ExpectedScalesAt8Percent[0], jitter.NextScale(0.08f));
    }

    [Fact]
    public void AJitteredScaleStaysWithinTheJitter()
    {
        SfxPitchJitter jitter = SfxPitchJitter.SeededFrom(12_345);

        for (int i = 0; i < 1_000; i++)
        {
            float scale = jitter.NextScale(0.08f);
            Assert.InRange(scale, 0.92f, 1.08f);
        }
    }

    [Fact]
    public void AClockThatMixesToZeroUsesTheFallbackSeed()
    {
        SfxPitchJitter zeroMixed = SfxPitchJitter.SeededFrom(SeedMix);
        SfxPitchJitter fallbackSeeded = SfxPitchJitter.SeededFrom(SeedMix ^ 0x5EED1234L);

        Assert.Equal(fallbackSeeded.NextScale(0.08f), zeroMixed.NextScale(0.08f));
    }

    [Fact]
    public void ANegativeJitterIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SfxPitchJitter.SeededFrom(1).NextScale(-0.01f));
}
