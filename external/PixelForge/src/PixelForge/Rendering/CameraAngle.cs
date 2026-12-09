using System.Numerics;

namespace PixelForge.Rendering;

/// <summary>A viewing direction: yaw around +Y and pitch down from the horizon, in degrees.</summary>
public sealed record CameraAngle(float YawDegrees, float PitchDegrees)
{
    /// <summary>Rational 2:1-friendly three-quarter hero angle: atan(0.5) yaw and asin(0.25) pitch.</summary>
    public static CameraAngle ThreeQuarter { get; } = new(26.565f, 14.478f);

    /// <summary>True 2:1 dimetric pixel-art angle on both horizontal axes.</summary>
    public static CameraAngle Isometric { get; } = new(45f, 30f);

    /// <summary>Low heroic pitch that gives bosses and titans imposing vertical presence.</summary>
    public static CameraAngle HeroLow { get; } = new(24f, 6f);

    /// <summary>Wider broadside 3/4 view emphasizing rifles, polearms and quadrupeds.</summary>
    public static CameraAngle Broadside { get; } = new(36f, 12f);

    /// <summary>Tighter near-frontal 3/4 hero angle showcasing faces and chest heraldry.</summary>
    public static CameraAngle FrontHero { get; } = new(14f, 10f);

    /// <summary>Pure front view for multi-view inspection.</summary>
    public static CameraAngle Front { get; } = new(0f, 8f);

    /// <summary>Pure right profile view for multi-view inspection.</summary>
    public static CameraAngle Side { get; } = new(90f, 8f);

    /// <summary>Pure rear view for multi-view inspection.</summary>
    public static CameraAngle Back { get; } = new(180f, 10f);

    /// <summary>The unit direction from the subject toward the camera: what a prop turns to face to be seen broadside.</summary>
    public Vector3 ToViewer
    {
        get
        {
            float yaw = YawDegrees * (MathF.PI / 180f);
            float pitch = PitchDegrees * (MathF.PI / 180f);
            return new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
        }
    }
}
