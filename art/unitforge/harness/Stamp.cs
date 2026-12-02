using PixelForge.Imaging;
using PixelForge.Palette;

/// <summary>
/// A tiny hand-drawn pixel pattern: an eye, a mouth, a whole face. Each row is a string and each character names an ink;
/// '.' leaves the rendered pixel alone. Four characters shade the rendered surface in its own colour ramp instead of
/// covering it: '-' one step darker, '=' two steps darker, '+' one step lighter, ',' as it is; and under those four, any
/// crease line the renderer drew across the mark's skin is smoothed away. The anchor pixel lands on the projected mark:
/// the centre pixel, or the centre of row <see cref="Row"/> when that is set.
/// </summary>
public sealed record Stamp(string[] Rows, IReadOnlyDictionary<char, Rgba32> Inks)
{
    public int Width => Rows[0].Length;

    public int Height => Rows.Length;

    public int AnchorX => (Width - 1) / 2;

    public int AnchorY => Row ?? (Height - 1) / 2;

    /// <summary>The anchor row, when it is not the middle one: a whole face anchors on its eye line.</summary>
    public int? Row { get; init; }

    /// <summary>Whether the right half is the left half mirrored, so each pixel has a twin across the centre column.</summary>
    public bool Symmetric { get; init; }

    public static Stamp Of(IReadOnlyDictionary<char, Rgba32> inks, params string[] rows) => new(rows, inks);

    /// <summary>
    /// A stamp symmetric by construction, anchored on the centre of row <paramref name="row"/>: each row is drawn from its
    /// left edge to its centre column inclusive, and the right half is that row mirrored.
    /// </summary>
    public static Stamp Mirrored(IReadOnlyDictionary<char, Rgba32> inks, int row, params string[] halves) =>
        new(halves.Select(h => h + new string(h[..^1].Reverse().ToArray())).ToArray(), inks) { Row = row, Symmetric = true };

    /// <summary>The ramp steps a shading character moves the surface by; null for an ink or '.'.</summary>
    public static int? Shade(char c) => c switch { '-' => -1, '=' => -2, '+' => 1, ',' => 0, _ => null };

    /// <summary>A named set of inks: ('k', "#140c0a") pairs.</summary>
    public static IReadOnlyDictionary<char, Rgba32> Palette(params (char Key, string Hex)[] inks) =>
        inks.ToDictionary(i => i.Key, i => Rgb.FromHex(i.Hex).ToRgba32());

    /// <summary>The mirror image, for the far side of a pair. The anchor stays on the same pixel column from the centre.</summary>
    public Stamp Flipped() => this with { Rows = Rows.Select(r => new string(r.Reverse().ToArray())).ToArray() };

    /// <summary>This stamp widened by <paramref name="columns"/> columns of plain skin (',') on each side, its anchor kept.</summary>
    public Stamp Padded(int columns)
    {
        string skin = new(',', columns);
        return this with { Rows = Rows.Select(r => skin + r + skin).ToArray() };
    }
}
