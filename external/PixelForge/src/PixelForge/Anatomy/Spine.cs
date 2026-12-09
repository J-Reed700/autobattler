using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>
/// The solved centre line of a body. <see cref="TorsoRotation"/> is the upper body's twist and lean, and
/// <see cref="HeadRotation"/> adds the head's own turn; the pelvis always faces +Z.
/// </summary>
public sealed record Spine(
    Vector3 Pelvis,
    Vector3 Waist,
    Vector3 Chest,
    Vector3 Neck,
    Vector3 Head,
    Quaternion TorsoRotation,
    Quaternion HeadRotation);
