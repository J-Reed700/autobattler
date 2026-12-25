using System.Runtime.InteropServices;
using AstralBreach.Audio.Dsp;

namespace AstralBreach.Audio.Synthesis;

/// <summary>
/// Bakes a recipe into a <see cref="PcmClip"/>: runs it for its duration, then puts every sample through the
/// finishing chain all cues share (gentle DC block, clickless edge ramps, tanh soft clip) and quantizes it.
/// </summary>
public static class SfxRenderer
{
    /// <summary>The shortest clip rendered, so even a near-zero duration leaves room for the edge ramps.</summary>
    private const int MinimumSampleCount = 64;

    /// <summary>Renders a fresh recipe from <paramref name="createRecipe"/>; a recipe carries one render's state.</summary>
    public static PcmClip Render(Func<ISfxRecipe> createRecipe)
    {
        ArgumentNullException.ThrowIfNull(createRecipe);
        ISfxRecipe recipe = createRecipe();
        if (!double.IsFinite(recipe.DurationSeconds) || recipe.DurationSeconds <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(createRecipe), recipe.DurationSeconds, "Recipe duration must be finite and positive.");
        }

        int sampleCount = (int)Math.Round(recipe.DurationSeconds * SampleRate.Hertz);
        if (sampleCount < MinimumSampleCount)
        {
            throw new ArgumentOutOfRangeException(nameof(createRecipe), sampleCount, $"Recipe must produce at least {MinimumSampleCount} samples.");
        }
        var edges = new EdgeRamp(sampleCount);
        var dcBlocker = new DcBlocker();
        var pcm = new byte[sampleCount * Pcm16.BytesPerSample];

        for (int n = 0; n < sampleCount; n++)
        {
            var time = new SampleTime(n * SampleRate.Period, (double)n / (sampleCount - 1));
            double dry = recipe.NextSample(time);
            double clamped = Math.Clamp(Math.Tanh(dcBlocker.Process(dry) * edges.GainAt(n)), -1.0, 1.0);
            Pcm16.Write(pcm, n, clamped);
        }

        return new PcmClip(Pcm16.MonoFormat, ImmutableCollectionsMarshal.AsImmutableArray(pcm));
    }
}
