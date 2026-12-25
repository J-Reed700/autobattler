using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>Right and left target positions for a pair of mech limbs.</summary>
public readonly record struct MechLimbTargets(Vector3 Right, Vector3 Left);
