using PixelForge.Imaging;

namespace PixelForge.Palette;

/// <summary>An sRGB colour with channels in [0, 1].</summary>
public readonly record struct Rgb(float R, float G, float B)
{
    public static Rgb FromHex(string hex)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hex);
        string digits = hex.TrimStart('#');
        if (digits.Length != 6)
        {
            throw new FormatException($"Colour '{hex}' is not #RRGGBB.");
        }

        int value = int.Parse(digits, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture);
        return new Rgb(((value >> 16) & 0xFF) / 255f, ((value >> 8) & 0xFF) / 255f, (value & 0xFF) / 255f);
    }

    public Rgb Lerp(Rgb other, float t) => new(R + ((other.R - R) * t), G + ((other.G - G) * t), B + ((other.B - B) * t));

    public Rgba32 ToRgba32(byte alpha = byte.MaxValue) => new(ToByte(R), ToByte(G), ToByte(B), alpha);

    private static byte ToByte(float channel) => (byte)Math.Clamp((int)MathF.Round(channel * 255f), 0, 255);
}
