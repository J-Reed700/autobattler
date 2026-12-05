using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>
/// The faces of a bipyramid: a ring of points with an apex over it and another under it, each apex joined to every
/// neighbouring pair of the ring. Every face looks away from the shape's middle.
/// </summary>
internal static class Bipyramid
{
    /// <summary>
    /// The faces of the bipyramid with <paramref name="top"/> and <paramref name="bottom"/> as apexes over <paramref name="ring"/>:
    /// for each neighbouring pair of the ring in order, the top's face and then the bottom's.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="ring"/> has fewer than three points, which close no shape.</exception>
    public static ImmutableArray<Triangle> Faces(Vector3 top, Vector3 bottom, ReadOnlySpan<Vector3> ring)
    {
        if (ring.Length < 3)
        {
            throw new ArgumentException("A ring of fewer than three points closes no shape.", nameof(ring));
        }

        Vector3 middle = top + bottom;
        foreach (Vector3 point in ring)
        {
            middle += point;
        }

        middle /= ring.Length + 2;

        ImmutableArray<Triangle>.Builder faces = ImmutableArray.CreateBuilder<Triangle>(ring.Length * 2);
        for (int i = 0; i < ring.Length; i++)
        {
            int next = (i + 1) % ring.Length;
            faces.Add(Outward(new Triangle(top, ring[i], ring[next]), middle));
            faces.Add(Outward(new Triangle(bottom, ring[next], ring[i]), middle));
        }

        return faces.MoveToImmutable();
    }

    /// <summary>The faces of a diamond: apexes <paramref name="halfHeight"/> over and under a square ring that reaches <paramref name="halfWidth"/> out.</summary>
    public static ImmutableArray<Triangle> Diamond(float halfHeight, float halfWidth) => Faces(
        new Vector3(0.0f, halfHeight, 0.0f),
        new Vector3(0.0f, -halfHeight, 0.0f),
        [
            new Vector3(0.0f, 0.0f, -halfWidth),
            new Vector3(halfWidth, 0.0f, 0.0f),
            new Vector3(0.0f, 0.0f, halfWidth),
            new Vector3(-halfWidth, 0.0f, 0.0f),
        ]);

    private static Triangle Outward(Triangle face, Vector3 middle) =>
        face.Normal.Dot(face.Center - middle) < 0.0f ? face.Flipped() : face;
}
