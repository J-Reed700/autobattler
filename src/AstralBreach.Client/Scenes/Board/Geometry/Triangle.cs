using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>
/// One face of a mesh, wound as Godot front-faces it: clockwise seen from outside, so the cross product of its first
/// two edges points into the shape.
/// </summary>
internal readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C)
{
    /// <summary>The middle of the face.</summary>
    public Vector3 Center => (A + B + C) * (1.0f / 3.0f);

    /// <summary>Which way the face looks, as a vector as long as twice its area.</summary>
    public Vector3 Normal => (C - A).Cross(B - A);

    /// <summary>The same face seen from the other side.</summary>
    public Triangle Flipped() => new(A, C, B);
}
