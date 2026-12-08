using System.Globalization;

namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Validated <c>#RRGGBB</c> hex color normalized to uppercase. Only <see cref="Parse"/> and <see cref="TryParse"/> make
/// one; the <c>default</c> value is not a color, and every member that reads it throws rather than answer black.
/// </summary>
public readonly record struct HexColor
{
    private const int HexStringLength = 7;
    private readonly string? _value;
    private readonly byte _r;
    private readonly byte _g;
    private readonly byte _b;

    private HexColor(string value, byte r, byte g, byte b)
    {
        _value = value;
        _r = r;
        _g = g;
        _b = b;
    }

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a parsed color.</exception>
    public string Value => _value ?? throw Uninitialized();

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a parsed color.</exception>
    public byte R => _value is null ? throw Uninitialized() : _r;

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a parsed color.</exception>
    public byte G => _value is null ? throw Uninitialized() : _g;

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a parsed color.</exception>
    public byte B => _value is null ? throw Uninitialized() : _b;

    /// <summary>Parses a <c>#RRGGBB</c> color string, throwing when invalid.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid <c>#RRGGBB</c> hex color.</exception>
    public static HexColor Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return TryParse(value, out HexColor color)
            ? color
            : throw new FormatException($"'{value}' is not a valid #RRGGBB hex color.");
    }

    /// <summary>Attempts to parse <paramref name="value"/> as a <c>#RRGGBB</c> hex color.</summary>
    public static bool TryParse(string? value, out HexColor color)
    {
        if (value is not null
            && value.Length == HexStringLength
            && value[0] == '#'
            && TryParseByte(value[1], value[2], out byte r)
            && TryParseByte(value[3], value[4], out byte g)
            && TryParseByte(value[5], value[6], out byte b))
        {
            color = new HexColor(string.Create(CultureInfo.InvariantCulture, $"#{r:X2}{g:X2}{b:X2}"), r, g, b);
            return true;
        }

        color = default;
        return false;
    }

    public override string ToString() => Value;

    private static InvalidOperationException Uninitialized() => new("HexColor is uninitialized.");

    private static bool TryParseByte(char high, char low, out byte value)
    {
        if (TryParseNibble(high, out int hi) && TryParseNibble(low, out int lo))
        {
            value = (byte)((hi << 4) | lo);
            return true;
        }

        value = 0;
        return false;
    }

    private static bool TryParseNibble(char c, out int nibble)
    {
        if (c is >= '0' and <= '9')
        {
            nibble = c - '0';
            return true;
        }

        if (c is >= 'A' and <= 'F')
        {
            nibble = c - 'A' + 10;
            return true;
        }

        if (c is >= 'a' and <= 'f')
        {
            nibble = c - 'a' + 10;
            return true;
        }

        nibble = 0;
        return false;
    }
}
