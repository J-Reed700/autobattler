using System.Collections.Immutable;

namespace PixelForge.Imaging;

/// <summary>Pixel neighbourhood offsets.</summary>
internal static class Neighbours
{
    public static ImmutableArray<(int Dx, int Dy)> Four { get; } = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    public static ImmutableArray<(int Dx, int Dy)> Eight { get; } = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1)];
}
