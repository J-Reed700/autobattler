using PixelForge.Imaging;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Passes;

/// <summary>
/// Removes stray single-pixel noise: isolated surface pixels surrounded by one tone, isolated interior crease
/// dots floating inside flat planes, and 6-of-8 jaggies along straight edges. Checkerboard dithering survives
/// because its diagonal neighbours share its tone.
/// </summary>
public static class OrphanCleanupPass
{
    public static void Apply(ToneMap tones)
    {
        ArgumentNullException.ThrowIfNull(tones);
        ToneMap source = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                tones[x, y] = CleanTexel(source, x, y);
            }
        }
    }

    private static ToneTexel CleanTexel(ToneMap source, int x, int y)
    {
        ToneTexel self = source[x, y];
        return self.Kind switch
        {
            ToneKind.InnerLine or ToneKind.Rim => CleanIsolatedKind(source, x, y, self),
            ToneKind.Surface => MajoritySurface(source, x, y, self) ?? self,
            ToneKind.Empty or ToneKind.Outline or ToneKind.Glow or ToneKind.Glint => self,
            _ => throw new ArgumentOutOfRangeException(nameof(source), self.Kind, "Unsupported tone kind."),
        };
    }

    private static ToneTexel CleanIsolatedKind(ToneMap source, int x, int y, ToneTexel self)
    {
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            ToneTexel n = source.At(x + dx, y + dy);
            if (n.Kind == self.Kind && n.Material == self.Material)
            {
                return self;
            }
        }

        return BestOrthogonalSurface(source, x, y, self.Material) ?? self;
    }

    private static ToneTexel? BestOrthogonalSurface(ToneMap source, int x, int y, MaterialSlot material)
    {
        Span<ToneTexel> matching = stackalloc ToneTexel[4];
        int matchCount = CollectOrthogonalMatches(source, x, y, material, matching, out ToneTexel? anySurface);
        if (matchCount == 0)
        {
            return anySurface;
        }

        return PickMostFrequentOrMedian(matching[..matchCount]);
    }

    private static int CollectOrthogonalMatches(
        ToneMap source,
        int x,
        int y,
        MaterialSlot material,
        Span<ToneTexel> matching,
        out ToneTexel? anySurface)
    {
        int matchCount = 0;
        anySurface = null;
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.Kind != ToneKind.Surface)
            {
                continue;
            }

            anySurface ??= candidate;
            if (candidate.Material == material)
            {
                matching[matchCount++] = candidate;
            }
        }

        return matchCount;
    }

    private static ToneTexel PickMostFrequentOrMedian(ReadOnlySpan<ToneTexel> matching)
    {
        ToneTexel best = matching[0];
        int bestCount = 0;
        for (int i = 0; i < matching.Length; i++)
        {
            int count = CountInSpan(matching, matching[i]);
            if (count > bestCount)
            {
                bestCount = count;
                best = matching[i];
            }
        }

        return bestCount > 1 ? best : MedianByTone(matching);
    }

    private static int CountInSpan(ReadOnlySpan<ToneTexel> items, ToneTexel target)
    {
        int count = 0;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == target)
            {
                count++;
            }
        }

        return count;
    }

    private static ToneTexel? MajoritySurface(ToneMap source, int x, int y, ToneTexel self)
    {
        ToneTexel best = default;
        int bestCount = 0;
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.Kind != ToneKind.Surface || candidate.Material != self.Material || candidate == self)
            {
                continue;
            }

            int count = CountMatching(source, x, y, candidate);
            if (count > bestCount)
            {
                bestCount = count;
                best = candidate;
            }
        }

        if (bestCount >= 6)
        {
            return best;
        }

        return HighContrastSpeckleReplacement(source, x, y, self);
    }

    private static ToneTexel? HighContrastSpeckleReplacement(ToneMap source, int x, int y, ToneTexel self)
    {
        Span<ToneTexel> allOrtho = stackalloc ToneTexel[4];
        Span<ToneTexel> highContrastOrtho = stackalloc ToneTexel[4];
        (int allCount, int highCount, bool hasLowContrast) = ClassifyOrthogonalSurface(source, x, y, self, allOrtho, highContrastOrtho);
        if (allCount >= 3 && CountMatching(source, x, y, self) == 0)
        {
            return MedianByTone(allOrtho[..allCount]);
        }

        if (hasLowContrast || highCount < 2)
        {
            return null;
        }

        return CountDiagonalMatches(source, x, y, self) <= 1 ? MedianByTone(highContrastOrtho[..highCount]) : null;
    }

    private static (int AllCount, int HighCount, bool HasLowContrast) ClassifyOrthogonalSurface(
        ToneMap source,
        int x,
        int y,
        ToneTexel self,
        Span<ToneTexel> allOrtho,
        Span<ToneTexel> highContrastOrtho)
    {
        int allCount = 0;
        int highCount = 0;
        bool hasLowContrast = false;
        foreach ((int dx, int dy) in Neighbours.Four)
        {
            ToneTexel candidate = source.At(x + dx, y + dy);
            if (candidate.Kind != ToneKind.Surface || candidate.Material != self.Material)
            {
                continue;
            }

            allOrtho[allCount++] = candidate;
            if (Math.Abs(candidate.Tone - self.Tone) < 2)
            {
                hasLowContrast = true;
            }
            else
            {
                highContrastOrtho[highCount++] = candidate;
            }
        }

        return (allCount, highCount, hasLowContrast);
    }

    private static int CountDiagonalMatches(ToneMap source, int x, int y, ToneTexel self)
    {
        int count = 0;
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            if (dx != 0 && dy != 0 && source.At(x + dx, y + dy) == self)
            {
                count++;
            }
        }

        return count;
    }

    private static ToneTexel MedianByTone(ReadOnlySpan<ToneTexel> items)
    {
        Span<ToneTexel> sorted = stackalloc ToneTexel[4];
        int len = Math.Min(4, items.Length);
        items[..len].CopyTo(sorted);
        for (int i = 1; i < len; i++)
        {
            ToneTexel key = sorted[i];
            int j = i - 1;
            while (j >= 0 && sorted[j].Tone > key.Tone)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = key;
        }

        return sorted[len / 2];
    }

    private static int CountMatching(ToneMap source, int x, int y, ToneTexel target)
    {
        int count = 0;
        foreach ((int dx, int dy) in Neighbours.Eight)
        {
            if (source.At(x + dx, y + dy) == target)
            {
                count++;
            }
        }

        return count;
    }
}
