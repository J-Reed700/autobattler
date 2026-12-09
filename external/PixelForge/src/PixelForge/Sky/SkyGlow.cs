using System.Numerics;

namespace PixelForge.Sky;

/// <summary>The halo a celestial body throws on the sky behind it, in canvas pixels.</summary>
public sealed record SkyGlow(Vector2 Center, float Radius);
