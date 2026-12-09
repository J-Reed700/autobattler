using System.Collections.Immutable;
using PixelForge.Imaging;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>When a semantic override layer executes relative to silhouette outline and glow generation.</summary>
public enum OverrideStage
{
    /// <summary>Applied after line thinning and before <see cref="OutlinePass"/> so outlines re-wrap sculpted pixels.</summary>
    PreOutline = 0,

    /// <summary>Applied after <see cref="GlowPass"/> and before <see cref="ToneResolver"/> to edit outline, glow, or surface tones directly.</summary>
    PostOutline = 1,
}

/// <summary>Operation performed by a single <see cref="SemanticOverrideOp"/> on a <see cref="ToneMap"/> texel.</summary>
public enum SemanticOpKind
{
    /// <summary>Replaces the texel with an explicit <see cref="ToneKind"/>, <see cref="MaterialSlot"/>, and palette tone index.</summary>
    Set = 0,

    /// <summary>Shifts an existing non-empty texel's palette tone index by <see cref="SemanticOverrideOp.ToneDelta"/>.</summary>
    Delta = 1,

    /// <summary>Clears the texel to <see cref="ToneTexel.Empty"/>.</summary>
    Erase = 2,
}

/// <summary>Blending mode used when compositing an <see cref="RgbaOverrideLayer"/> onto a <see cref="PixelCanvas"/>.</summary>
public enum RgbaBlendMode
{
    Normal = 0,
    Multiply = 1,
    Add = 2,
}

/// <summary>One coordinate-addressed edit in palette/tone space.</summary>
public readonly record struct SemanticOverrideOp(
    int X,
    int Y,
    SemanticOpKind Op,
    ToneKind Kind = ToneKind.Surface,
    MaterialSlot Material = MaterialSlot.None,
    int Tone = 0,
    int ToneDelta = 0)
{
    public static SemanticOverrideOp Set(int x, int y, ToneKind kind, MaterialSlot material, int tone) =>
        new(x, y, SemanticOpKind.Set, kind, material, tone, 0);

    public static SemanticOverrideOp Delta(int x, int y, int toneDelta) =>
        new(x, y, SemanticOpKind.Delta, ToneKind.Empty, MaterialSlot.None, 0, toneDelta);

    public static SemanticOverrideOp Erase(int x, int y) =>
        new(x, y, SemanticOpKind.Erase);
}

/// <summary>An ordered list of palette-space pixel edits executed at <see cref="Stage"/>.</summary>
public sealed record SemanticOverrideLayer(
    string Id,
    string Name,
    OverrideStage Stage,
    bool Visible,
    bool Locked,
    ImmutableArray<SemanticOverrideOp> Ops);

/// <summary>One straight-alpha RGBA pixel override at canvas coordinates (<see cref="X"/>, <see cref="Y"/>).</summary>
public readonly record struct RgbaOverridePixel(int X, int Y, Rgba32 Color);

/// <summary>An ordered sparse RGBA paint layer composited after <see cref="ToneResolver"/>.</summary>
public sealed record RgbaOverrideLayer(
    string Id,
    string Name,
    bool Visible,
    bool Locked,
    float Opacity,
    RgbaBlendMode BlendMode,
    ImmutableArray<RgbaOverridePixel> Pixels);

/// <summary>Pure, zero-I/O override layer stack (semantic <see cref="ToneMap"/> edits and final RGBA paint layers).</summary>
public sealed record PixelOverrideSet(
    ImmutableArray<SemanticOverrideLayer> SemanticLayers,
    ImmutableArray<RgbaOverrideLayer> RgbaLayers)
{
    public static PixelOverrideSet Empty { get; } = new([], []);

    public bool IsEmpty => SemanticLayers.IsDefaultOrEmpty && RgbaLayers.IsDefaultOrEmpty;

    public bool HasSemanticStage(OverrideStage stage)
    {
        if (SemanticLayers.IsDefaultOrEmpty)
        {
            return false;
        }

        foreach (SemanticOverrideLayer layer in SemanticLayers)
        {
            if (layer.Visible && layer.Stage == stage && !layer.Ops.IsDefaultOrEmpty)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasVisibleRgbaLayers
    {
        get
        {
            if (RgbaLayers.IsDefaultOrEmpty)
            {
                return false;
            }

            foreach (RgbaOverrideLayer layer in RgbaLayers)
            {
                if (layer.Visible && layer.Opacity > 0f && !layer.Pixels.IsDefaultOrEmpty)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
