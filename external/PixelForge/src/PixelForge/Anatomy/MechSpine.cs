using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>Solved spine joints and orientations for a heavy mech skeleton.</summary>
public sealed record MechSpine(
    Vector3 Pelvis,
    Vector3 Waist,
    Vector3 Chest,
    Vector3 Head,
    Quaternion TorsoRotation,
    Quaternion HeadRotation);
