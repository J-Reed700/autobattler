using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using PixelForge.Imaging;

/// <summary>Minimal non-interlaced PNG decoder (8-bit RGB/RGBA/grey, 1-8 bit indexed) for glTF atlases.</summary>
public static class PngDecoder
{
    public static PixelCanvas Decode(byte[] png)
    {
        int pos = 8, w = 0, h = 0, depth = 0, colorType = 0;
        byte[] plte = [], trns = [];
        using var idat = new MemoryStream();
        while (pos < png.Length)
        {
            int len = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(pos));
            string type = Encoding.ASCII.GetString(png, pos + 4, 4);
            ReadOnlySpan<byte> data = png.AsSpan(pos + 8, len);
            if (type == "IHDR")
            {
                w = BinaryPrimitives.ReadInt32BigEndian(data);
                h = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
                depth = data[8];
                colorType = data[9];
                if (data[12] != 0) throw new NotSupportedException("Interlaced PNG.");
            }
            else if (type == "PLTE") plte = data.ToArray();
            else if (type == "tRNS") trns = data.ToArray();
            else if (type == "IDAT") idat.Write(data);
            pos += 12 + len;
            if (type == "IEND") break;
        }
        idat.Position = 0;
        using var z = new ZLibStream(idat, CompressionMode.Decompress);
        using var raw = new MemoryStream();
        z.CopyTo(raw);
        return Unfilter(raw.ToArray(), w, h, depth, colorType, plte, trns);
    }

    private static PixelCanvas Unfilter(byte[] bytes, int w, int h, int depth, int colorType, byte[] plte, byte[] trns)
    {
        if (depth == 16) throw new NotSupportedException("16-bit PNG.");
        int channels = colorType switch { 0 => 1, 2 => 3, 3 => 1, 4 => 2, 6 => 4, _ => throw new NotSupportedException() };
        int bits = channels * depth;
        int stride = ((w * bits) + 7) / 8;
        int bpp = Math.Max(1, bits / 8);
        var cur = new byte[stride];
        var prev = new byte[stride];
        var canvas = new PixelCanvas(w, h);
        int p = 0;
        for (int y = 0; y < h; y++)
        {
            int filter = bytes[p++];
            Array.Copy(bytes, p, cur, 0, stride);
            p += stride;
            for (int i = 0; i < stride; i++)
            {
                int a = i >= bpp ? cur[i - bpp] : 0, b = prev[i], c = i >= bpp ? prev[i - bpp] : 0;
                int add = filter switch { 0 => 0, 1 => a, 2 => b, 3 => (a + b) / 2, 4 => Paeth(a, b, c), _ => throw new InvalidDataException() };
                cur[i] = (byte)(cur[i] + add);
            }
            for (int x = 0; x < w; x++) canvas[x, y] = Pixel(cur, x, colorType, depth, plte, trns);
            (cur, prev) = (prev, cur);
        }
        return canvas;
    }

    private static Rgba32 Pixel(byte[] row, int x, int colorType, int depth, byte[] plte, byte[] trns)
    {
        if (depth < 8)
        {
            int bit = x * depth;
            int v = (row[bit / 8] >> (8 - depth - (bit % 8))) & ((1 << depth) - 1);
            if (colorType == 3) return new Rgba32(plte[v * 3], plte[(v * 3) + 1], plte[(v * 3) + 2], v < trns.Length ? trns[v] : (byte)255);
            byte g = (byte)(v * 255 / ((1 << depth) - 1));
            return new Rgba32(g, g, g, 255);
        }
        return colorType switch
        {
            2 => new Rgba32(row[x * 3], row[(x * 3) + 1], row[(x * 3) + 2], 255),
            6 => new Rgba32(row[x * 4], row[(x * 4) + 1], row[(x * 4) + 2], row[(x * 4) + 3]),
            3 => new Rgba32(plte[row[x] * 3], plte[(row[x] * 3) + 1], plte[(row[x] * 3) + 2], row[x] < trns.Length ? trns[row[x]] : (byte)255),
            4 => new Rgba32(row[x * 2], row[x * 2], row[x * 2], row[(x * 2) + 1]),
            _ => new Rgba32(row[x], row[x], row[x], 255),
        };
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }
}
