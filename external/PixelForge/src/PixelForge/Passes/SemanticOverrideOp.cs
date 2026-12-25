using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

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
