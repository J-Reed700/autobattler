using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Passes;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units;

/// <summary>A built unit 3D SDF model together with bone-anchored 2D pixel stamps and joint markers for inspection.</summary>
public sealed record UnitModelAssembly(
    SdfModel Model,
    ImmutableArray<PixelStamp> Stamps,
    ImmutableArray<Vector3> DebugJoints);
