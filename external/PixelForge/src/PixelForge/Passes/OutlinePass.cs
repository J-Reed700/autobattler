using PixelForge.Imaging;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// A one-pixel exterior silhouette in the "selective outline" (selout) style: the outline takes the colour
/// family of the surface it borders and is lighter where that surface is lit, instead of a uniform black.
/// </summary>
public sealed class OutlinePass(ScenePalette palette)
{
    public void Apply(ToneMap tones)
    {
        ArgumentNullException.ThrowIfNull(tones);
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                if (source[x, y].Kind == ToneKind.Empty && BrightestBodyNeighbour(source, x, y) is ToneTexel neighbour)
                {
                    tones[x, y] = new ToneTexel(ToneKind.Outline, neighbour.Material, OutlineTone(neighbour));
                }
            }
        }
    }

    private int OutlineTone(ToneTexel neighbour)
    {
        SurfaceStyle style = palette[neighbour.Material];
        if (style.Emissive || neighbour.Kind is ToneKind.Rim or ToneKind.Glint || neighbour.Tone >= style.Ramp.Count - 2)
        {
            return 2;
        }

        return neighbour.Tone >= Math.Max(2, style.Ramp.Count - 3) ? 1 : 0;
    }

    private static ToneTexel? BrightestBodyNeighbour(ToneMap source, int x, int y)
    {
        ToneTexel? best = null;
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.IsBody && (best is null || candidate.Tone > best.Value.Tone))
            {
                best = candidate;
            }
        }

        return best;
    }
}
