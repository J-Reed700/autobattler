namespace PixelForge.Shading;

/// <summary>The 4×4 Bayer threshold matrix, computed from bit interleaving rather than stored.</summary>
public static class OrderedDither
{
    /// <summary>The Bayer threshold at a pixel, in [0, 1).</summary>
    public static float Threshold(int x, int y)
    {
        int xor = (x ^ y) & 3;
        int row = y & 3;
        int value = ((xor & 1) << 3) | ((row & 1) << 2) | (xor & 2) | ((row & 2) >> 1);
        return (value + 0.5f) / 16f;
    }
}
