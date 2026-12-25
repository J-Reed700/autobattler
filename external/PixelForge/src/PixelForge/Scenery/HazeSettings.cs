using PixelForge.Palette;

namespace PixelForge.Scenery;

/// <summary>Aerial-perspective haze parameters for <see cref="AtmospherePass"/>.</summary>
public readonly record struct HazeSettings(
    Rgb Color,
    float TopAmount,
    float HorizonAmount,
    int HorizonRow,
    float EmissiveScale = 1f);
