using System.Buffers.Binary;
using System.IO.Compression;
using PixelForge.Imaging;

namespace AstralBreach.Art.Sheet;

/// <summary>Encodes a <see cref="PixelCanvas"/> as an RGBA8 PNG (the game uploads raw RGBA bytes instead).</summary>
public static class PngEncoder
{
    private const byte ColorTypeRgba = 6;
    private const byte BitDepth = 8;

    public static byte[] Encode(PixelCanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        using var output = new MemoryStream();
        output.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        WriteChunk(output, "IHDR", Header(canvas));
        WriteChunk(output, "IDAT", CompressedRows(canvas));
        WriteChunk(output, "IEND", []);
        return output.ToArray();
    }

    private static byte[] Header(PixelCanvas canvas)
    {
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0), canvas.Width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), canvas.Height);
        header[8] = BitDepth;
        header[9] = ColorTypeRgba;
        return header;
    }

    private static byte[] CompressedRows(PixelCanvas canvas)
    {
        byte[] rgba = canvas.ToRgbaBytes();
        int stride = canvas.Width * 4;
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true))
        {
            for (int y = 0; y < canvas.Height; y++)
            {
                zlib.WriteByte(0);
                zlib.Write(rgba, y * stride, stride);
            }
        }

        return compressed.ToArray();
    }

    private static void WriteChunk(Stream output, string type, byte[] data)
    {
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, data.Length);
        output.Write(length);
        byte[] typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        output.Write(typeBytes);
        output.Write(data);
        uint crc = Crc32.Append(Crc32.Seed, typeBytes);
        crc = Crc32.Append(crc, data) ^ Crc32.Seed;
        Span<byte> crcBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc);
        output.Write(crcBytes);
    }
}
