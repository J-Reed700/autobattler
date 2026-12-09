namespace PixelForge.Imaging;

/// <summary>A mutable grid of <see cref="Rgba32"/> pixels; the unit of output for every PixelForge render.</summary>
public sealed class PixelCanvas
{
    private readonly Rgba32[] _pixels;

    public PixelCanvas(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
        _pixels = new Rgba32[width * height];
    }

    private PixelCanvas(int width, int height, Rgba32[] pixels)
    {
        Width = width;
        Height = height;
        _pixels = pixels;
    }

    public int Width { get; }

    public int Height { get; }

    public Rgba32 this[int x, int y]
    {
        get => _pixels[Index(x, y)];
        set => _pixels[Index(x, y)] = value;
    }

    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public PixelCanvas Clone() => new(Width, Height, (Rgba32[])_pixels.Clone());

    /// <summary>Returns a copy mirrored horizontally across X.</summary>
    public PixelCanvas FlipHorizontal()
    {
        var flipped = new PixelCanvas(Width, Height);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                flipped[Width - 1 - x, y] = this[x, y];
            }
        }

        return flipped;
    }

    /// <summary>Writes the pixels as tightly packed RGBA8 rows, top row first.</summary>
    public byte[] ToRgbaBytes()
    {
        byte[] bytes = new byte[_pixels.Length * 4];
        for (int i = 0; i < _pixels.Length; i++)
        {
            Rgba32 p = _pixels[i];
            bytes[i * 4] = p.R;
            bytes[(i * 4) + 1] = p.G;
            bytes[(i * 4) + 2] = p.B;
            bytes[(i * 4) + 3] = p.A;
        }

        return bytes;
    }

    /// <summary>Returns a copy enlarged by an integer factor with nearest-neighbour sampling, so every source pixel stays a crisp block.</summary>
    public PixelCanvas Upscale(int factor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factor);
        var scaled = new PixelCanvas(Width * factor, Height * factor);
        for (int y = 0; y < scaled.Height; y++)
        {
            for (int x = 0; x < scaled.Width; x++)
            {
                scaled[x, y] = this[x / factor, y / factor];
            }
        }

        return scaled;
    }

    /// <summary>Alpha-composites <paramref name="source"/> over this canvas with its top-left corner at (<paramref name="left"/>, <paramref name="top"/>).</summary>
    public void Blit(PixelCanvas source, int left, int top)
    {
        ArgumentNullException.ThrowIfNull(source);
        for (int y = 0; y < source.Height; y++)
        {
            int dstY = top + y;
            if ((uint)dstY >= (uint)Height)
            {
                continue;
            }

            for (int x = 0; x < source.Width; x++)
            {
                int dstX = left + x;
                if ((uint)dstX >= (uint)Width)
                {
                    continue;
                }

                Rgba32 s = source[x, y];
                if (s.A == byte.MaxValue)
                {
                    this[dstX, dstY] = s;
                }
                else if (s.A > 0)
                {
                    this[dstX, dstY] = BlendOver(s, this[dstX, dstY]);
                }
            }
        }
    }

    private static Rgba32 BlendOver(Rgba32 src, Rgba32 dst)
    {
        float sa = src.A / 255f;
        float da = dst.A / 255f;
        float outA = sa + (da * (1f - sa));
        if (outA <= 0f)
        {
            return Rgba32.Transparent;
        }

        float invOut = 1f / outA;
        byte r = (byte)Math.Clamp((int)MathF.Round(((src.R * sa) + (dst.R * da * (1f - sa))) * invOut), 0, 255);
        byte g = (byte)Math.Clamp((int)MathF.Round(((src.G * sa) + (dst.G * da * (1f - sa))) * invOut), 0, 255);
        byte b = (byte)Math.Clamp((int)MathF.Round(((src.B * sa) + (dst.B * da * (1f - sa))) * invOut), 0, 255);
        byte a = (byte)Math.Clamp((int)MathF.Round(outA * 255f), 0, 255);
        return new Rgba32(r, g, b, a);
    }

    private int Index(int x, int y)
    {
        if (!Contains(x, y))
        {
            throw new ArgumentOutOfRangeException(nameof(x), $"Pixel ({x}, {y}) is outside the {Width}x{Height} canvas.");
        }

        return (y * Width) + x;
    }
}
