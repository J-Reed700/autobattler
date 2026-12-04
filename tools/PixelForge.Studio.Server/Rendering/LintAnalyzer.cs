using System.Collections.Immutable;
using System.Globalization;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Fast pure-C# pixel lint analyzer detecting isolated, thin, and detached sprite defects.</summary>
public sealed class LintAnalyzer
{
    private const int IsolatedRgbThreshold = 96;
    private const int MinThinRun = 6;
    private static readonly ImmutableArray<(int Dx, int Dy)> FourNeighbors = [(1, 0), (-1, 0), (0, 1), (0, -1)];
    private static readonly ImmutableArray<(int Dx, int Dy)> EightNeighbors =
        [(-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1)];

    /// <summary>Analyzes an RGBA8 sprite buffer and returns detected lint defects with coordinates.</summary>
    public IReadOnlyList<LintFlagDto> Analyze(byte[] rgba, int width, int height, IReadOnlyList<FaceBoxDto> faceBoxes)
    {
        ArgumentNullException.ThrowIfNull(rgba);
        ArgumentNullException.ThrowIfNull(faceBoxes);
        if (rgba.Length != width * height * 4)
        {
            return [];
        }

        List<LintFlagDto> flags = [];
        bool[] opaque = BuildOpaqueMask(rgba, width, height);
        CollectDetachedFlags(opaque, width, height, flags);
        CollectIsolatedFlags(rgba, opaque, width, height, faceBoxes, flags);
        CollectThinFlags(opaque, width, height, flags);
        return flags;
    }

    private static bool[] BuildOpaqueMask(byte[] rgba, int width, int height)
    {
        bool[] mask = new bool[width * height];
        for (int i = 0; i < mask.Length; i++)
        {
            mask[i] = rgba[(i * 4) + 3] > 0;
        }

        return mask;
    }

    private static void CollectDetachedFlags(bool[] opaque, int width, int height, List<LintFlagDto> flags)
    {
        List<List<(int X, int Y)>> components = FindComponents(opaque, width, height);
        if (components.Count <= 1)
        {
            return;
        }

        components.Sort((a, b) => b.Count.CompareTo(a.Count));
        for (int i = 1; i < components.Count; i++)
        {
            List<(int X, int Y)> comp = components[i];
            int cx = (int)MathF.Round((float)comp.Average(p => p.X));
            int cy = (int)MathF.Round((float)comp.Average(p => p.Y));
            string severity = comp.Count >= 12 ? "error" : "warn";
            string msg = string.Create(CultureInfo.InvariantCulture, $"Detached {comp.Count}px island near ({cx}, {cy})");
            flags.Add(new LintFlagDto { Kind = "detached", Severity = severity, X = cx, Y = cy, Message = msg });
        }
    }

    private static List<List<(int X, int Y)>> FindComponents(bool[] opaque, int width, int height)
    {
        bool[] seen = new bool[opaque.Length];
        List<List<(int X, int Y)>> components = [];
        Queue<(int X, int Y)> queue = new();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int idx = (y * width) + x;
                if (!opaque[idx] || seen[idx])
                {
                    continue;
                }

                components.Add(FloodComponent(opaque, seen, queue, width, height, x, y));
            }
        }

        return components;
    }

    private static List<(int X, int Y)> FloodComponent(
        bool[] opaque,
        bool[] seen,
        Queue<(int X, int Y)> queue,
        int width,
        int height,
        int startX,
        int startY)
    {
        List<(int X, int Y)> comp = [];
        seen[(startY * width) + startX] = true;
        queue.Enqueue((startX, startY));
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            comp.Add((x, y));
            foreach ((int dx, int dy) in EightNeighbors)
            {
                int nx = x + dx;
                int ny = y + dy;
                if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
                {
                    continue;
                }

                int nIdx = (ny * width) + nx;
                if (opaque[nIdx] && !seen[nIdx])
                {
                    seen[nIdx] = true;
                    queue.Enqueue((nx, ny));
                }
            }
        }

        return comp;
    }

    private static void CollectIsolatedFlags(
        byte[] rgba,
        bool[] opaque,
        int width,
        int height,
        IReadOnlyList<FaceBoxDto> faceBoxes,
        List<LintFlagDto> flags)
    {
        int count = 0;
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                if (!opaque[(y * width) + x] || InsideAnyFaceBox(x, y, faceBoxes))
                {
                    continue;
                }

                if (IsIsolatedPixel(rgba, opaque, width, x, y))
                {
                    flags.Add(new LintFlagDto
                    {
                        Kind = "isolated",
                        Severity = "warn",
                        X = x,
                        Y = y,
                        Message = string.Create(CultureInfo.InvariantCulture, $"Isolated contrast/4-neighbor pixel at ({x}, {y})"),
                    });
                    if (++count >= 24)
                    {
                        return;
                    }
                }
            }
        }
    }

    private static bool IsIsolatedPixel(byte[] rgba, bool[] opaque, int width, int x, int y)
    {
        int fourOpaque = 0;
        foreach ((int dx, int dy) in FourNeighbors)
        {
            if (opaque[((y + dy) * width) + x + dx])
            {
                fourOpaque++;
            }
        }

        if (fourOpaque == 0)
        {
            return true;
        }

        int selfOff = ((y * width) + x) * 4;
        int minDiff = int.MaxValue;
        foreach ((int dx, int dy) in EightNeighbors)
        {
            int nIdx = ((y + dy) * width) + x + dx;
            if (!opaque[nIdx])
            {
                return false;
            }

            int nOff = nIdx * 4;
            int diff = Math.Abs(rgba[selfOff] - rgba[nOff])
                + Math.Abs(rgba[selfOff + 1] - rgba[nOff + 1])
                + Math.Abs(rgba[selfOff + 2] - rgba[nOff + 2]);
            minDiff = Math.Min(minDiff, diff);
        }

        return minDiff > IsolatedRgbThreshold;
    }

    private static void CollectThinFlags(bool[] opaque, int width, int height, List<LintFlagDto> flags)
    {
        bool[] visited = new bool[opaque.Length];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int idx = (y * width) + x;
                if (!opaque[idx] || visited[idx])
                {
                    continue;
                }

                if (IsThinPixel(opaque, width, height, x, y))
                {
                    List<(int X, int Y)> run = TraceThinCluster(opaque, visited, width, height, x, y);
                    if (run.Count >= MinThinRun)
                    {
                        (int mx, int my) = run[run.Count / 2];
                        string msg = string.Create(CultureInfo.InvariantCulture, $"Thin 1px run of {run.Count}px at ({mx}, {my})");
                        flags.Add(new LintFlagDto { Kind = "thin", Severity = "warn", X = mx, Y = my, Message = msg });
                    }
                }
            }
        }
    }

    private static bool IsThinPixel(bool[] opaque, int width, int height, int x, int y) =>
        (RunLength(opaque, width, height, x, y, 1, 0) >= MinThinRun && RunLength(opaque, width, height, x, y, 0, 1) == 1) ||
        (RunLength(opaque, width, height, x, y, 0, 1) >= MinThinRun && RunLength(opaque, width, height, x, y, 1, 0) == 1) ||
        (RunLength(opaque, width, height, x, y, 1, 1) >= MinThinRun && RunLength(opaque, width, height, x, y, 1, -1) == 1) ||
        (RunLength(opaque, width, height, x, y, 1, -1) >= MinThinRun && RunLength(opaque, width, height, x, y, 1, 1) == 1);

    private static int RunLength(bool[] opaque, int width, int height, int x, int y, int dx, int dy)
    {
        int count = 1;
        for (int dir = -1; dir <= 1; dir += 2)
        {
            int cx = x + (dir * dx);
            int cy = y + (dir * dy);
            while ((uint)cx < (uint)width && (uint)cy < (uint)height && opaque[(cy * width) + cx])
            {
                count++;
                cx += dir * dx;
                cy += dir * dy;
            }
        }

        return count;
    }

    private static List<(int X, int Y)> TraceThinCluster(
        bool[] opaque,
        bool[] visited,
        int width,
        int height,
        int startX,
        int startY)
    {
        List<(int X, int Y)> cluster = [];
        Queue<(int X, int Y)> queue = new();
        visited[(startY * width) + startX] = true;
        queue.Enqueue((startX, startY));
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            cluster.Add((x, y));
            foreach ((int dx, int dy) in EightNeighbors)
            {
                int nx = x + dx;
                int ny = y + dy;
                if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
                {
                    continue;
                }

                int idx = (ny * width) + nx;
                if (!visited[idx] && opaque[idx] && IsThinPixel(opaque, width, height, nx, ny))
                {
                    visited[idx] = true;
                    queue.Enqueue((nx, ny));
                }
            }
        }

        return cluster;
    }

    private static bool InsideAnyFaceBox(int x, int y, IReadOnlyList<FaceBoxDto> faceBoxes)
    {
        foreach (FaceBoxDto box in faceBoxes)
        {
            if (x >= box.X && x < box.X + box.W && y >= box.Y && y < box.Y + box.H)
            {
                return true;
            }
        }

        return false;
    }
}
