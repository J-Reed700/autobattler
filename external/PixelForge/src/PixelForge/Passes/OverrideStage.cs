namespace PixelForge.Passes;

/// <summary>When a semantic override layer executes relative to silhouette outline and glow generation.</summary>
public enum OverrideStage
{
    /// <summary>Applied after line thinning and before <see cref="OutlinePass"/> so outlines re-wrap sculpted pixels.</summary>
    PreOutline = 0,

    /// <summary>Applied after <see cref="GlowPass"/> and before <see cref="ToneResolver"/> to edit outline, glow, or surface tones directly.</summary>
    PostOutline = 1,
}
