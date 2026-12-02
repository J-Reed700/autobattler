using System.Numerics;

/// <summary>
/// A cubic Bézier curve through four control points, sampled into a path for a tube: antennae, tentacles, arms, cables.
/// The curve leaves <see cref="From"/> toward <see cref="Lead"/> and arrives at <see cref="To"/> from <see cref="Trail"/>.
/// </summary>
public sealed record Curve(Vector3 From, Vector3 Lead, Vector3 Trail, Vector3 To)
{
    /// <summary>The point <paramref name="t"/> of the way along the curve.</summary>
    public Vector3 At(float t)
    {
        float s = 1f - t;
        return (From * (s * s * s)) + (Lead * (3f * s * s * t)) + (Trail * (3f * s * t * t)) + (To * (t * t * t));
    }

    /// <summary>The curve sampled at <paramref name="points"/> evenly spaced steps from end to end.</summary>
    public Vector3[] Path(int points) => [.. Enumerable.Range(0, points).Select(i => At(i / (points - 1f)))];
}
