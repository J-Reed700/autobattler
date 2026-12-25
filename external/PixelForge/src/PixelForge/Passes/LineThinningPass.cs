using System.Collections.Immutable;
using PixelForge.Imaging;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// Morphological pixel-art cleanup: thins 2-pixel L-corners on interior crease lines down to crisp 1-pixel
/// diagonal steps without breaking connectivity, and trims isolated 1-pixel silhouette spurs.
/// </summary>
public static class LineThinningPass
{
    public static void Apply(ToneMap tones, ScenePalette? palette = null)
    {
        ArgumentNullException.ThrowIfNull(tones);
        ThinInnerCorners(tones);
        TrimSilhouetteSpurs(tones, palette);
    }

    private static void ThinInnerCorners(ToneMap tones)
    {
        for (int parity = 0; parity < 2; parity++)
        {
            for (int y = 0; y < tones.Height; y++)
            {
                for (int x = 0; x < tones.Width; x++)
                {
                    if (((x + y) & 1) == parity
                        && tones[x, y].Kind == ToneKind.InnerLine
                        && IsRedundantCorner(tones, x, y))
                    {
                        tones[x, y] = BestSurfaceNeighbour(tones, x, y) ?? tones[x, y];
                    }
                }
            }
        }
    }

    private static readonly ImmutableArray<(int Dx, int Dy)> CornerQuadrants = [(1, -1), (1, 1), (-1, 1), (-1, -1)];

    private static bool IsRedundantCorner(ToneMap source, int x, int y)
    {
        foreach ((int dx, int dy) in CornerQuadrants)
        {
            if (IsInner(source, x + dx, y)
                && IsInner(source, x, y + dy)
                && !IsInner(source, x - dx, y)
                && !IsInner(source, x, y - dy)
                && !IsInner(source, x - dx, y - dy))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInner(ToneMap source, int x, int y) => source.At(x, y).Kind == ToneKind.InnerLine;

    private static ToneTexel? BestSurfaceNeighbour(ToneMap source, int x, int y)
    {
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.Kind == ToneKind.Surface)
            {
                return candidate;
            }
        }

        return null;
    }

    private static void TrimSilhouetteSpurs(ToneMap tones, ScenePalette? palette)
    {
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel self = source[x, y];
                if (!self.IsBody || (palette is not null && palette[self.Material].Emissive))
                {
                    continue;
                }

                if (OrthoBodyCount(source, x, y) <= 1 && EightBodyCount(source, x, y) <= 1)
                {
                    tones[x, y] = ToneTexel.Empty;
                }
            }
        }
    }

    private static int OrthoBodyCount(ToneMap source, int x, int y)
    {
        int count = 0;
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            if (source.At(x + dx, y + dy).IsBody)
            {
                count++;
            }
        }

        return count;
    }

    private static int EightBodyCount(ToneMap source, int x, int y)
    {
        int count = 0;
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            if (source.At(x + dx, y + dy).IsBody)
            {
                count++;
            }
        }

        return count;
    }
}
