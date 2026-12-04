using PixelForge.Imaging;

namespace AstralBreach.Art.Sheet;

/// <summary>Lays tiles out in a grid with a gutter, for side-by-side review.</summary>
internal static class ContactSheet
{
    private const int Gutter = 2;
    private static readonly Rgba32 GutterColor = new(18, 18, 24, 255);

    public static PixelCanvas Build(IReadOnlyList<PixelCanvas> tiles, int columns)
    {
        if (tiles.Count == 0)
        {
            throw new ArgumentException("Nothing to lay out.", nameof(tiles));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);

        int tileW = tiles.Max(t => t.Width);
        int tileH = tiles.Max(t => t.Height);
        int rows = (tiles.Count + columns - 1) / columns;
        var sheet = new PixelCanvas((columns * (tileW + Gutter)) + Gutter, (rows * (tileH + Gutter)) + Gutter);
        for (int y = 0; y < sheet.Height; y++)
        {
            for (int x = 0; x < sheet.Width; x++)
            {
                sheet[x, y] = GutterColor;
            }
        }

        for (int i = 0; i < tiles.Count; i++)
        {
            sheet.Blit(tiles[i], Gutter + ((i % columns) * (tileW + Gutter)), Gutter + ((i / columns) * (tileH + Gutter)));
        }

        return sheet;
    }
}
