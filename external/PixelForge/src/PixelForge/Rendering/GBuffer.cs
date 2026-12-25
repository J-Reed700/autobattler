namespace PixelForge.Rendering;

public sealed class GBuffer
{
    private readonly GBufferTexel[] _texels;

    public GBuffer(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
        _texels = new GBufferTexel[width * height];
    }

    public int Width { get; }

    public int Height { get; }

    public GBufferTexel this[int x, int y]
    {
        get => _texels[IndexOf(x, y)];
        set => _texels[IndexOf(x, y)] = value;
    }

    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    /// <summary>The texel at (x, y), or a miss when the coordinate is off the buffer.</summary>
    public GBufferTexel At(int x, int y) => Contains(x, y) ? _texels[(y * Width) + x] : GBufferTexel.Miss;

    public GBuffer Clone()
    {
        var copy = new GBuffer(Width, Height);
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
