using PixelForge.Imaging;

/// <summary>
/// A figure alone, for scripts/lint.py and scripts/lookpage.py: its clear ground keyed to pure magenta, a colour no
/// palette uses, so empty pixels stay told apart from the sheet's gutters and from the darkest outline.
/// </summary>
public static class Cutout
{
    /// <summary>The colour empty pixels take.</summary>
    public static readonly Rgba32 Key = new(255, 0, 255, 255);

    /// <summary><paramref name="sprite"/>, every clear pixel set to <see cref="Key"/>.</summary>
    public static PixelCanvas Keyed(PixelCanvas sprite)
    {
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A == 0) sprite[x, y] = Key;
            }
        }
        return sprite;
    }
}
