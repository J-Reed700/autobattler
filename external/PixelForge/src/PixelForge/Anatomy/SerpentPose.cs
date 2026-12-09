namespace PixelForge.Anatomy;

/// <summary>Coiling postures for serpentine leviathans and leeches.</summary>
public sealed record SerpentPose(float YawDegrees, float CoilTightness, float RiseHeight, int Segments = 18)
{
    public static SerpentPose CoiledRear { get; } = new(YawDegrees: -20f, CoilTightness: 0.82f, RiseHeight: 1.45f);

    public static SerpentPose StrikeArch { get; } = new(YawDegrees: 16f, CoilTightness: 0.65f, RiseHeight: 1.62f);

    public static SerpentPose HoverCoil { get; } = new(YawDegrees: -32f, CoilTightness: 0.90f, RiseHeight: 1.32f);
}
