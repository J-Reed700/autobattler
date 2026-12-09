using PixelForge.Sdf;

namespace PixelForge.Shading;

/// <summary>A pixel described in palette terms (material + ramp index) before it becomes a colour.</summary>
public readonly record struct ToneTexel(ToneKind Kind, MaterialSlot Material, int Tone)
{
    public static ToneTexel Empty => default;

    public bool IsBody => Kind is ToneKind.Surface or ToneKind.Glint or ToneKind.Rim or ToneKind.InnerLine;
}
