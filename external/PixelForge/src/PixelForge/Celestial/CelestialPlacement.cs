namespace PixelForge.Celestial;

/// <summary>
/// Where a celestial body sits in the sky: its centre as fractions of the canvas and its square tile size in pixels.
/// </summary>
public sealed record CelestialPlacement(CelestialKind Kind, float CenterX, float CenterY, int Size);
