namespace PixelForge.Rendering;

/// <summary>Ambient occlusion and directional shadow terms computed in SDF space at a surface hit.</summary>
public readonly record struct TexelLighting(float Occlusion, float Shadow);
