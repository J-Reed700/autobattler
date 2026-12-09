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
        get => _texels[(y * Width) + x];
        set => _texels[(y * Width) + x] = value;
    }

    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    /// <summary>The texel at (x, y), or a miss when the coordinate is off the buffer.</summary>
    public GBufferTexel At(int x, int y) => Contains(x, y) ? this[x, y] : GBufferTexel.Miss;
}
