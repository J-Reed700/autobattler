using PixelForge.Rendering;

/// <summary>
/// The one framing of a unit tier for its game token. The bake ships a render framed this way and the Studio paints on the
/// same render, so a pixel painted in the Studio lands on the same pixel of the shipped token.
/// </summary>
public static class TokenFraming
{
    /// <summary>The default token's width and height in pixels.</summary>
    public const int Size = 256;

    /// <summary>The native token width and height in pixels for Colossal bosses.</summary>
    public const int ColossalSize = 512;

    private static readonly FrameMargins Margins = new(Left: 10, Top: 10, Right: 10, Bottom: 10);
    private static readonly FrameMargins ColossalMargins = new(Left: 20, Top: 20, Right: 20, Bottom: 20);

    /// <summary>The camera that fits <paramref name="tris"/> to the default token, so each tier fills its own token.</summary>
    public static OrthoCamera Fit(List<MeshTri> tris) => Fit(tris, Size);

    /// <summary>The camera that fits <paramref name="tris"/> to a square token of <paramref name="size"/> pixels.</summary>
    public static OrthoCamera Fit(List<MeshTri> tris, int size)
    {
        FrameMargins margins = size switch
        {
            Size => Margins,
            ColossalSize => ColossalMargins,
            _ => throw new ArgumentOutOfRangeException(nameof(size), size, $"Unsupported token size {size}; expected {Size} or {ColossalSize}."),
        };
        return MeshProto.Fit(MeshProto.Points(tris), size, size, margins);
    }
}
