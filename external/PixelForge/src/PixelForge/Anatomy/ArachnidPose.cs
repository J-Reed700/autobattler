namespace PixelForge.Anatomy;

/// <summary>Stance presets for six-legged arachnid and mantis insectoids.</summary>
public sealed record ArachnidPose(
    float YawDegrees,
    float BodyHeight,
    float PitchDegrees,
    float LegSpread,
    float AbdomenScale)
{
    public static ArachnidPose Prowl { get; } = new(YawDegrees: 12f, BodyHeight: 0.60f, PitchDegrees: 0f, LegSpread: 0.64f, AbdomenScale: 1f);

    public static ArachnidPose Rearing { get; } = new(YawDegrees: 8f, BodyHeight: 0.72f, PitchDegrees: -14f, LegSpread: 0.68f, AbdomenScale: 1f);

    public static ArachnidPose BroodHunched { get; } = new(YawDegrees: 14f, BodyHeight: 0.52f, PitchDegrees: 8f, LegSpread: 0.70f, AbdomenScale: 1.38f);
}
