namespace PixelForge.Rendering;

/// <summary>Raymarch quality knobs, in world units.</summary>
public sealed record MarchSettings(int MaxSteps, float HitEpsilon, float NormalEpsilon, int ShadowSteps, float ShadowSoftness)
{
    public static MarchSettings Standard { get; } = new(MaxSteps: 160, HitEpsilon: 0.0015f, NormalEpsilon: 0.004f, ShadowSteps: 48, ShadowSoftness: 10f);
}
