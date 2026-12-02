namespace PixelForge.Studio.Server.Imaging;

/// <summary>Mutable RGBA8 image buffer used by pure C# PNG encoding, decoding, and annotation rendering.</summary>
public sealed class RgbaImage
{
    /// <summary>Initializes a blank transparent image.</summary>
    public RgbaImage(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
        Data = new byte[width * height * 4];
    }

    /// <summary>Initializes an image wrapping an existing tightly-packed RGBA8 byte array.</summary>
    public RgbaImage(int width, int height, byte[] data)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentNullException.ThrowIfNull(data);
        if (data.Length != width * height * 4)
        {
            throw new ArgumentException("Data length does not match dimensions.", nameof(data));
        }

        Width = width;
        Height = height;
        Data = data;
    }

    /// <summary>Image width in pixels.</summary>
    public int Width { get; }

    /// <summary>Image height in pixels.</summary>
    public int Height { get; }

    /// <summary>Tightly packed RGBA8 pixel data (top row first).</summary>
    public byte[] Data { get; }

    /// <summary>Sets a pixel if within bounds.</summary>
    public void SetPixel(int x, int y, byte r, byte g, byte b, byte a = 255)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height)
        {
            return;
        }

        int i = ((y * Width) + x) * 4;
        Data[i] = r;
        Data[i + 1] = g;
        Data[i + 2] = b;
        Data[i + 3] = a;
    }

    /// <summary>Alpha-blends a pixel over the existing buffer if within bounds.</summary>
    public void BlendPixel(int x, int y, byte r, byte g, byte b, byte a)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height || a == 0)
        {
            return;
        }

        if (a == 255)
        {
            SetPixel(x, y, r, g, b, 255);
            return;
        }

        int i = ((y * Width) + x) * 4;
        float sa = a / 255f;
        float inv = 1f - sa;
        Data[i] = ClampByte((r * sa) + (Data[i] * inv));
        Data[i + 1] = ClampByte((g * sa) + (Data[i + 1] * inv));
        Data[i + 2] = ClampByte((b * sa) + (Data[i + 2] * inv));
        Data[i + 3] = ClampByte(MathF.Min(255f, (a + (Data[i + 3] * inv))));
    }

    /// <summary>Returns a nearest-neighbor upscaled copy.</summary>
    public RgbaImage ScaleNearest(int factor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factor);
        RgbaImage dst = new(Width * factor, Height * factor);
        for (int y = 0; y < dst.Height; y++)
        {
            int sy = y / factor;
            for (int x = 0; x < dst.Width; x++)
            {
                int srcOff = ((sy * Width) + (x / factor)) * 4;
                int dstOff = ((y * dst.Width) + x) * 4;
                dst.Data[dstOff] = Data[srcOff];
                dst.Data[dstOff + 1] = Data[srcOff + 1];
                dst.Data[dstOff + 2] = Data[srcOff + 2];
                dst.Data[dstOff + 3] = Data[srcOff + 3];
            }
        }

        return dst;
    }

    /// <summary>Crops a clamped rectangular region out of this image.</summary>
    public RgbaImage Crop(int x, int y, int width, int height)
    {
        int x0 = Math.Clamp(x, 0, Math.Max(0, Width - 1));
        int y0 = Math.Clamp(y, 0, Math.Max(0, Height - 1));
        int cw = Math.Clamp(width, 1, Width - x0);
        int ch = Math.Clamp(height, 1, Height - y0);
        RgbaImage dst = new(cw, ch);
        for (int row = 0; row < ch; row++)
        {
            Buffer.BlockCopy(Data, (((y0 + row) * Width) + x0) * 4, dst.Data, row * cw * 4, cw * 4);
        }

        return dst;
    }

    private static byte ClampByte(float v) => (byte)Math.Clamp((int)MathF.Round(v), 0, 255);
}
