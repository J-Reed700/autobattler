using System.Collections.Immutable;
using PixelForge.Shading;

namespace PixelForge.Passes;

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
