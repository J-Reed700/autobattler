using PixelForge.Imaging;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// A solid one-pixel aura in a dim tone beyond the outline of glowing parts: bloom, expressed in whole pixels.
/// Solid rather than dithered, because at sprite scale a checkered aura reads as a dotted ring, not a glow.
/// </summary>
public sealed class GlowPass(ScenePalette palette)
{
    public void Apply(ToneMap tones)
    {
        ArgumentNullException.ThrowIfNull(tones);
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                if (source[x, y].Kind == ToneKind.Empty && GlowingNeighbour(source, x, y) is ToneTexel glowing)
                {
                    int glowTone = Math.Max(0, palette[glowing.Material].Ramp.Count - 4);
                    tones[x, y] = new ToneTexel(ToneKind.Glow, glowing.Material, glowTone);
                }
            }
        }
    }

    private ToneTexel? GlowingNeighbour(ToneMap source, int x, int y)
    {
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.Kind == ToneKind.Outline && palette[candidate.Material].Emissive)
            {
                return candidate;
            }
        }

        return null;
    }
}
