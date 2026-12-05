using PixelForge.Rendering;

/// <summary>
/// The one framing of a unit tier for its game token. The bake ships a render framed this way and the Studio paints on the
/// same render, so a pixel painted in the Studio lands on the same pixel of the shipped token.
/// </summary>
public static class TokenFraming
{
    /// <summary>The token's width and height in pixels.</summary>
    public const int Size = 256;

    private static readonly FrameMargins Margins = new(Left: 10, Top: 10, Right: 10, Bottom: 10);

    /// <summary>The camera that fits <paramref name="tris"/> to the token, so each tier fills its own token.</summary>
    public static OrthoCamera Fit(List<MeshTri> tris) => MeshProto.Fit(MeshProto.Points(tris), Size, Size, Margins);
}
