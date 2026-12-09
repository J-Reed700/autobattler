using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>One sampled station along a serpentine spine.</summary>
public readonly record struct SpineStation(Vector3 Position, Vector3 Tangent, Vector3 Up, float Radius);
