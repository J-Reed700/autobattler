namespace PixelForge.Anatomy;

/// <summary>
/// A body's build. <see cref="Muscle"/> and <see cref="Heft"/> run from 0 (lean, slight) to 1 (heavily muscled,
/// broad and thick-waisted). <see cref="Height"/> scales the whole figure: 1 is a figure two world units tall.
/// <see cref="Proportions"/> says how the figure is drawn: realistic, or enlarged for small sprites.
/// </summary>
public sealed record BodyBuild
{
    public BodyBuild(float muscle, float heft, float height, Proportions proportions)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(muscle, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(muscle, 1f);
        ArgumentOutOfRangeException.ThrowIfLessThan(heft, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(heft, 1f);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentNullException.ThrowIfNull(proportions);
        Muscle = muscle;
        Heft = heft;
        Height = height;
        Proportions = proportions;
    }

    public float Muscle { get; }

    public float Heft { get; }

    public float Height { get; }

    public Proportions Proportions { get; }

    /// <summary>How much thicker than an average frame the limbs and chest are.</summary>
    public float Girth => 1f + (0.16f * Muscle) + (0.08f * Heft);

    /// <summary>How much wider than an average frame the waist and hips are.</summary>
    public float Breadth => 1f + (0.28f * Heft);

    public float ShoulderHalfWidth => (0.19f + (0.035f * Muscle) + (0.015f * Heft)) * Height * Proportions.Shoulders;

    public float HipHalfWidth => (0.095f + (0.02f * Heft)) * Height;

    /// <summary>The length unit for sculpting in the head frame: <see cref="Height"/> scaled by the head's proportion.</summary>
    public float HeadUnit => Height * Proportions.Head;

    /// <summary>The length unit for sculpting hands and anything gripped in them.</summary>
    public float HandUnit => Height * Proportions.Hands;

    /// <summary>The length unit for sculpting feet and footwear.</summary>
    public float FootUnit => Height * Proportions.Feet;
}
