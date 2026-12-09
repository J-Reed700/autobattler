using System.Collections.Immutable;
using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>
/// Surface of revolution created by revolving a closed 2D radial profile <c>(r, y)</c> around the +Y axis.
/// </summary>
public sealed record LatheShape : ISdfShape
{
    private readonly ImmutableArray<Vector2> _crossSection;
    private readonly float _stepScale;

    /// <summary>Gets the 2D radial profile points <c>(radius, y)</c>.</summary>
    public ImmutableArray<Vector2> Profile { get; }

    /// <summary>Gets the uniform surface dilation/rounding bevel radius.</summary>
    public float Bevel { get; }

    /// <summary>Gets the radial angular drapery fold amplitude.</summary>
    public float FoldAmplitude { get; }

    /// <summary>Gets the number of angular drapery folds around +Y.</summary>
    public int FoldCount { get; }

    /// <summary>Gets the angular phase offset of the folds in radians.</summary>
    public float FoldPhase { get; }

    /// <inheritdoc />
    public float BoundingRadius { get; }

    /// <summary>
    /// Initializes a new <see cref="LatheShape"/>.
    /// If the first and last points lie on the symmetry axis (<c>r &lt;= 1e-4</c>),
    /// the profile is automatically mirrored across <c>r = 0</c> so the interior core has exact negative SDF distance.
    /// </summary>
    /// <param name="profile">At least three <c>(radius, y)</c> coordinates defining the revolved silhouette.</param>
    /// <param name="bevel">Surface rounding radius.</param>
    /// <param name="foldAmplitude">Optional radial sine wave amplitude for cloth/drapery flutes.</param>
    /// <param name="foldCount">Number of angular flutes around the circumference.</param>
    /// <param name="foldPhase">Angular phase offset in radians.</param>
    public LatheShape(
        ImmutableArray<Vector2> profile,
        float bevel = 0f,
        float foldAmplitude = 0f,
        int foldCount = 0,
        float foldPhase = 0f)
    {
        if (profile.IsDefault || profile.Length < 3)
            throw new ArgumentException("LatheShape requires at least 3 profile points.", nameof(profile));

        Profile = profile;
        Bevel = MathF.Max(0f, bevel);
        FoldAmplitude = foldCount > 0 ? MathF.Max(0f, foldAmplitude) : 0f;
        FoldCount = FoldAmplitude > 0f ? foldCount : 0;
        FoldPhase = foldPhase;
        float slope = FoldCount > 0 ? FoldAmplitude * FoldCount * 0.65f : 0f;
        _stepScale = 1f / MathF.Sqrt(1f + (slope * slope));
        _crossSection = BuildCrossSection(profile);
        BoundingRadius = MathF.Sqrt(PolygonExtrudeShape.MaxRadiusSquared(_crossSection)) + Bevel + FoldAmplitude + 0.01f;
    }

    /// <inheritdoc />
    public float Distance(Vector3 p)
    {
        float r = MathF.Sqrt((p.X * p.X) + (p.Z * p.Z));
        if (FoldCount > 0)
        {
            float theta = MathF.Atan2(p.Z, p.X);
            float ripple = FoldAmplitude * MathF.Sin((theta * FoldCount) + FoldPhase);
            r = MathF.Max(0f, r - ripple);
        }

        Vector2 q = new(r, p.Y);
        return (PolygonExtrudeShape.Poly2D(_crossSection, q) - Bevel) * _stepScale;
    }

    private static ImmutableArray<Vector2> BuildCrossSection(ImmutableArray<Vector2> profile)
    {
        bool touchesAxis = profile[0].X <= 1e-4f && profile[^1].X <= 1e-4f;
        if (!touchesAxis)
            return profile;

        var builder = ImmutableArray.CreateBuilder<Vector2>((profile.Length * 2) - 2);
        builder.AddRange(profile);
        for (int i = profile.Length - 2; i >= 1; i--)
            builder.Add(new Vector2(-profile[i].X, profile[i].Y));
        return builder.MoveToImmutable();
    }
}
