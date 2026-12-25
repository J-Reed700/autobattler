using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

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
