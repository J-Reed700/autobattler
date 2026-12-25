using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace PixelForge.Studio.Server.Imaging;

/// <summary>Pure C# non-interlaced PNG decoder and RGBA8 encoder with zero native dependencies.</summary>
public static class RawPngCodec
{
    private const uint CrcSeed = 0xFFFFFFFFu;
    private const uint CrcPolynomial = 0xEDB88320u;

    /// <summary>Decodes PNG bytes into an <see cref="RgbaImage"/>.</summary>
    public static RgbaImage Decode(byte[] png)
    {
        ArgumentNullException.ThrowIfNull(png);
        PngHeader header = ParseChunks(png, out byte[] plte, out byte[] trns, out byte[] compressed);
        byte[] raw = DecompressZlib(compressed);
        return Unfilter(raw, header, plte, trns);
    }

    /// <summary>Encodes an <see cref="RgbaImage"/> as a standard 8-bit RGBA PNG.</summary>
    public static byte[] Encode(RgbaImage image)
    {
        ArgumentNullException.ThrowIfNull(image);
        using MemoryStream output = new();
        output.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        WriteChunk(output, "IHDR", BuildHeader(image.Width, image.Height));
        WriteChunk(output, "IDAT", CompressRows(image));
        WriteChunk(output, "IEND", []);
        return output.ToArray();
    }

    private static PngHeader ParseChunks(byte[] png, out byte[] plte, out byte[] trns, out byte[] compressed)
    {
        PngHeader header = new(0, 0, 0, 0);
        plte = [];
        trns = [];
        using MemoryStream idat = new();
        int pos = 8;
        while (pos + 12 <= png.Length)
        {
            int len = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(pos));
            string type = Encoding.ASCII.GetString(png, pos + 4, 4);
            ReadOnlySpan<byte> data = png.AsSpan(pos + 8, len);
            if (type == "IHDR")
            {
                header = ReadHeader(data);
            }
            else if (type == "PLTE")
            {
                plte = data.ToArray();
            }
            else if (type == "tRNS")
            {
                trns = data.ToArray();
            }
            else if (type == "IDAT")
            {
                idat.Write(data);
            }

            pos += 12 + len;
            if (type == "IEND")
            {
                break;
            }
        }

        compressed = idat.ToArray();
        return header;
    }

    private static PngHeader ReadHeader(ReadOnlySpan<byte> data)
    {
        if (data[12] != 0)
        {
            throw new NotSupportedException("Interlaced PNGs are not supported.");
        }

        int width = BinaryPrimitives.ReadInt32BigEndian(data);
        int height = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
        return new PngHeader(width, height, data[8], data[9]);
    }

    private static byte[] DecompressZlib(byte[] compressed)
    {
        using MemoryStream input = new(compressed);
        using ZLibStream zlib = new(input, CompressionMode.Decompress);
        using MemoryStream raw = new();
        zlib.CopyTo(raw);
        return raw.ToArray();
    }

    private static RgbaImage Unfilter(byte[] bytes, PngHeader header, byte[] plte, byte[] trns)
    {
        if (header.Depth == 16)
        {
            throw new NotSupportedException("16-bit PNGs are not supported.");
        }

        int channels = header.ColorType switch { 0 => 1, 2 => 3, 3 => 1, 4 => 2, 6 => 4, _ => throw new NotSupportedException() };
        int bits = channels * header.Depth;
        int stride = ((header.Width * bits) + 7) / 8;
        int bpp = Math.Max(1, bits / 8);
        byte[] cur = new byte[stride];
        byte[] prev = new byte[stride];
        RgbaImage img = new(header.Width, header.Height);
        int p = 0;

        for (int y = 0; y < header.Height; y++)
        {
            byte filter = bytes[p++];
            Array.Copy(bytes, p, cur, 0, stride);
            p += stride;
            UnfilterRow(cur, prev, filter, bpp);
            WriteRowPixels(img, cur, y, header, plte, trns);
            (cur, prev) = (prev, cur);
        }

        return img;
    }

    private static void UnfilterRow(byte[] cur, byte[] prev, byte filter, int bpp)
    {
        for (int i = 0; i < cur.Length; i++)
        {
            int a = i >= bpp ? cur[i - bpp] : 0;
            int b = prev[i];
            int c = i >= bpp ? prev[i - bpp] : 0;
            int add = filter switch
            {
                0 => 0,
                1 => a,
                2 => b,
                3 => (a + b) / 2,
                4 => Paeth(a, b, c),
                _ => throw new InvalidDataException($"Unknown PNG filter {filter}."),
            };
            cur[i] = (byte)(cur[i] + add);
        }
    }

    private static void WriteRowPixels(RgbaImage img, byte[] row, int y, PngHeader header, byte[] plte, byte[] trns)
    {
        for (int x = 0; x < header.Width; x++)
        {
            (byte r, byte g, byte b, byte a) = ReadPixel(row, x, header, plte, trns);
            img.SetPixel(x, y, r, g, b, a);
        }
    }

    private static (byte R, byte G, byte B, byte A) ReadPixel(
        byte[] row,
        int x,
        PngHeader header,
        byte[] plte,
        byte[] trns)
    {
        if (header.Depth < 8)
        {
            int bit = x * header.Depth;
            int v = (row[bit / 8] >> (8 - header.Depth - (bit % 8))) & ((1 << header.Depth) - 1);
            if (header.ColorType == 3)
            {
                return (plte[v * 3], plte[(v * 3) + 1], plte[(v * 3) + 2], v < trns.Length ? trns[v] : (byte)255);
            }

            byte g = (byte)(v * 255 / ((1 << header.Depth) - 1));
            return (g, g, g, 255);
        }

        return header.ColorType switch
        {
            0 => (row[x], row[x], row[x], 255),
            2 => (row[x * 3], row[(x * 3) + 1], row[(x * 3) + 2], 255),
            6 => (row[x * 4], row[(x * 4) + 1], row[(x * 4) + 2], row[(x * 4) + 3]),
            3 => (plte[row[x] * 3], plte[(row[x] * 3) + 1], plte[(row[x] * 3) + 2], row[x] < trns.Length ? trns[row[x]] : (byte)255),
            4 => (row[x * 2], row[x * 2], row[x * 2], row[(x * 2) + 1]),
            _ => throw new NotSupportedException($"Unsupported PNG color type {header.ColorType}."),
        };
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int pa = Math.Abs(p - a);
        int pb = Math.Abs(p - b);
        int pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }

    private static byte[] BuildHeader(int width, int height)
    {
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0), width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 6;
        return header;
    }

    private static byte[] CompressRows(RgbaImage image)
    {
        int stride = image.Width * 4;
        using MemoryStream compressed = new();
        using (ZLibStream zlib = new(compressed, CompressionLevel.Optimal, leaveOpen: true))
        {
            for (int y = 0; y < image.Height; y++)
            {
                zlib.WriteByte(0);
                zlib.Write(image.Data, y * stride, stride);
            }
        }

        return compressed.ToArray();
    }

    private static void WriteChunk(Stream output, string type, byte[] data)
    {
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, data.Length);
        output.Write(length);
        byte[] typeBytes = Encoding.ASCII.GetBytes(type);
        output.Write(typeBytes);
        output.Write(data);

        uint crc = AppendCrc(CrcSeed, typeBytes);
        crc = AppendCrc(crc, data) ^ CrcSeed;
        Span<byte> crcBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc);
        output.Write(crcBytes);
    }

    private static uint AppendCrc(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (byte b in data)
        {
            crc ^= b;
            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1u) != 0 ? (crc >> 1) ^ CrcPolynomial : crc >> 1;
            }
        }

        return crc;
    }

    private sealed record PngHeader(int Width, int Height, int Depth, int ColorType);
}
