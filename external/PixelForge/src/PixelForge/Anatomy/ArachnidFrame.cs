using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>Core body segment positions and orientations for an arachnid skeleton.</summary>
public sealed record ArachnidFrame(
    Vector3 Thorax,
    Vector3 Abdomen,
    Vector3 Head,
    Quaternion Facing,
    Quaternion AbdomenRotation);
