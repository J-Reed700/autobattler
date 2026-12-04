using PixelForge.Composition;
using PixelForge.Rendering;

namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// Per-card declarative visual recipe driving camera pitch/yaw, facial expression stamp, chest/shield
/// emblem, attached silhouette hook, procedural armor pattern, lighting mood, backdrop motif, stance variant,
/// and subtle individual hue shift.
/// </summary>
public sealed record UnitArtRecipe(
    CameraAngle Camera,
    FaceExpression Expression,
    EmblemMark Emblem,
    SilhouetteHook Hook,
    ArmorPatternKind Pattern,
    LightMood Light,
    PortraitBackdropStyle Backdrop)
{
    public int PoseVariant { get; init; }

    public float AccentHueShift { get; init; }
}
