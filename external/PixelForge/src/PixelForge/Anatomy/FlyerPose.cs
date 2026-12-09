namespace PixelForge.Anatomy;

/// <summary>Flight orientation presets for hovering drones, moths, wisps, and aerial sacs.</summary>
public sealed record FlyerPose(float HoverHeight, float PitchDegrees, float YawDegrees, float RollDegrees)
{
    public static FlyerPose BankedDive { get; } = new(0.82f, 16f, 36f, -16f);

    public static FlyerPose Hovering { get; } = new(0.84f, 12f, 22f, 8f);

    public static FlyerPose SweptClimb { get; } = new(0.88f, 18f, 24f, 20f);
}
