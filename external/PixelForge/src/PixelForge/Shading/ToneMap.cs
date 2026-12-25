namespace PixelForge.Shading;

/// <summary>The sprite in palette space; post passes edit tones here so they never invent off-palette colours.</summary>
public sealed class ToneMap
{
    private readonly ToneTexel[] _texels;

    public ToneMap(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
        _texels = new ToneTexel[width * height];
    }

    public int Width { get; }

    public int Height { get; }

    public ToneTexel this[int x, int y]
    {
        get => _texels[IndexOf(x, y)];
        set => _texels[IndexOf(x, y)] = value;
    }

    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public ToneTexel At(int x, int y) => Contains(x, y) ? _texels[(y * Width) + x] : ToneTexel.Empty;

    public ToneMap Clone()
    {
        var copy = new ToneMap(Width, Height);
        Array.Copy(_texels, copy._texels, _texels.Length);
        return copy;
    }

    private int IndexOf(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, Width);
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);
        return (y * Width) + x;
    }
}
