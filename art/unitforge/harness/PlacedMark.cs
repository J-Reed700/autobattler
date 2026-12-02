using System.Numerics;

/// <summary>
/// A posed mark: world point and normal, the unit's overall scale, which sets how deep the mark reaches, and its stature,
/// the scale before the unit's tier grew it, which picks the pixels drawn for its size. Elites and champions stand taller,
/// but their eyes are the same pixels as the standard's: the same helm with bigger eyes reads as a different helm.
/// </summary>
public sealed record PlacedMark(Vector3 At, Vector3 Normal, float Scale, float Stature, Feature Draw)
{
    /// <summary>The mark carried by a rigid turn and uniform scale about the origin (presentation yaw, board size).</summary>
    public PlacedMark Moved(Matrix4x4 turn, float scale = 1f) => this with
    {
        At = Vector3.Transform(At, turn) * scale,
        Normal = Vector3.Normalize(Vector3.TransformNormal(Normal, turn)),
        Scale = Scale * scale,
        Stature = Stature * scale,
    };
}
