using PixelForge.Palette;

namespace AstralBreach.Art.Units.Profile;

/// <summary>The base colours of a faction's physical materials; a ramp is generated from each.</summary>
public sealed record BodyColors(Rgb Armor, Rgb Plate, Rgb Trim, Rgb Cloth, Rgb Gunmetal, Rgb Organic)
{
    /// <summary>Parses six space-separated hex colours in declaration order.</summary>
    public static BodyColors Parse(string hexes)
    {
        ArgumentNullException.ThrowIfNull(hexes);
        Rgb[] c = [.. hexes.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Rgb.FromHex)];
        return c.Length == 6
            ? new BodyColors(c[0], c[1], c[2], c[3], c[4], c[5])
            : throw new FormatException($"Expected six colours, got {c.Length}: '{hexes}'.");
    }
}
