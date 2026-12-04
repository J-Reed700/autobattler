using System.Globalization;

namespace PixelForge.Studio.Server.Imaging;

/// <summary>Pure C# straight-alpha RGBA pixel parsing and compositing helpers matching <c>OverridePass</c>.</summary>
public static class RgbaBlending
{
    /// <summary>Blends <paramref name="src"/> over <paramref name="dst"/> in-place for equal-sized RGBA8 buffers.</summary>
    public static void BlendOver(byte[] dst, byte[] src)
    {
        ArgumentNullException.ThrowIfNull(dst);
        ArgumentNullException.ThrowIfNull(src);
        int len = Math.Min(dst.Length, src.Length);
        for (int i = 0; i < len; i += 4)
        {
            byte sa = src[i + 3];
            if (sa == 0)
            {
                continue;
            }

            if (sa == 255)
            {
                dst[i] = src[i];
                dst[i + 1] = src[i + 1];
                dst[i + 2] = src[i + 2];
                dst[i + 3] = 255;
                continue;
            }

            CompositeAt(dst, i, src[i], src[i + 1], src[i + 2], sa / 255f, "normal");
        }
    }

    /// <summary>Normalizes a layer blend mode, rejecting unrecognized mode names.</summary>
    public static string NormalizeBlendMode(string? blendMode)
    {
        if (string.IsNullOrWhiteSpace(blendMode))
        {
            return "normal";
        }

        return blendMode.Trim().ToLowerInvariant() switch
        {
            "normal" => "normal",
            "multiply" => "multiply",
            "add" or "screen" => "add",
            _ => throw new InvalidDataException($"Unknown RGBA blendMode '{blendMode}'."),
        };
    }

    /// <summary>Composites one straight-alpha hex pixel onto <paramref name="rgbaBytes"/> in-place.</summary>
    public static void BlendHexPixel(
        byte[] rgbaBytes,
        int width,
        int x,
        int y,
        string hexRgba,
        float opacity,
        string blendMode)
    {
        ArgumentNullException.ThrowIfNull(rgbaBytes);
        int height = width > 0 ? rgbaBytes.Length / (width * 4) : 0;
        if ((uint)x >= (uint)width || (uint)y >= (uint)height)
        {
            return;
        }

        if (!TryParseHexRgba(hexRgba, out byte sr, out byte sg, out byte sb, out byte saRaw))
        {
            return;
        }

        float sa = (saRaw / 255f) * Math.Clamp(opacity, 0f, 1f);
        if (sa <= 0f)
        {
            return;
        }

        string mode = NormalizeBlendMode(blendMode);
        int idx = ((y * width) + x) * 4;
        CompositeAt(rgbaBytes, idx, sr, sg, sb, sa, mode);
    }

    /// <summary>Parses a <c>#RRGGBB</c> or <c>#RRGGBBAA</c> hex color, rejecting invalid alpha bytes.</summary>
    public static bool TryParseHexRgba(string? hex, out byte r, out byte g, out byte b, out byte a)
    {
        r = g = b = a = 0;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        ReadOnlySpan<char> span = hex.AsSpan().Trim();
        if (span.StartsWith("#", StringComparison.Ordinal))
        {
            span = span[1..];
        }

        if (span.Length is not (6 or 8) || !AllHexDigits(span))
        {
            return false;
        }

        if (!byte.TryParse(span[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) ||
            !byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g) ||
            !byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
        {
            return false;
        }

        if (span.Length == 8)
        {
            return byte.TryParse(span[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a);
        }

        a = byte.MaxValue;
        return true;
    }

    private static bool AllHexDigits(ReadOnlySpan<char> span)
    {
        foreach (char c in span)
        {
            if (!char.IsAsciiHexDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    private static void CompositeAt(
        byte[] dst,
        int idx,
        byte srByte,
        byte sgByte,
        byte sbByte,
        float sa,
        string mode)
    {
        if (mode == "normal" && sa >= 1f)
        {
            dst[idx] = srByte;
            dst[idx + 1] = sgByte;
            dst[idx + 2] = sbByte;
            dst[idx + 3] = 255;
            return;
        }

        float da = dst[idx + 3] / 255f;
        float outA = sa + (da * (1f - sa));
        if (outA <= 0f)
        {
            dst[idx] = dst[idx + 1] = dst[idx + 2] = dst[idx + 3] = 0;
            return;
        }

        float sr = srByte / 255f;
        float sg = sgByte / 255f;
        float sb = sbByte / 255f;
        float dr = dst[idx] / 255f;
        float dg = dst[idx + 1] / 255f;
        float db = dst[idx + 2] / 255f;
        (float br, float bg, float bb) = BlendChannels(sr, sg, sb, dr, dg, db, mode);

        float invOut = 1f / outA;
        dst[idx] = ToByte(((sa * (1f - da) * sr) + (da * (1f - sa) * dr) + (sa * da * br)) * invOut);
        dst[idx + 1] = ToByte(((sa * (1f - da) * sg) + (da * (1f - sa) * dg) + (sa * da * bg)) * invOut);
        dst[idx + 2] = ToByte(((sa * (1f - da) * sb) + (da * (1f - sa) * db) + (sa * da * bb)) * invOut);
        dst[idx + 3] = ToByte(outA);
    }

    private static (float R, float G, float B) BlendChannels(
        float sr,
        float sg,
        float sb,
        float dr,
        float dg,
        float db,
        string mode) => mode switch
    {
        "multiply" => (sr * dr, sg * dg, sb * db),
        "add" => (MathF.Min(1f, sr + dr), MathF.Min(1f, sg + dg), MathF.Min(1f, sb + db)),
        _ => (sr, sg, sb),
    };

    private static byte ToByte(float unit) =>
        (byte)Math.Clamp((int)MathF.Round(unit * 255f), 0, 255);
}
