namespace PixelForge.Imaging;

/// <summary>An 8-bit-per-channel sRGB pixel with straight alpha.</summary>
public readonly record struct Rgba32(byte R, byte G, byte B, byte A)
{
    public static Rgba32 Transparent => default;

    public bool IsOpaque => A == byte.MaxValue;
}
