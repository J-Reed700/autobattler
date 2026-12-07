using PixelForge.Imaging;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Shading;

/// <summary>
/// One shaded render of a unit tier with the token composite built from it. The token render is the one both the Studio
/// paints on and the bake ships; the board render is the Studio's board-size preview.
/// </summary>
public sealed record TierRender(
    PixelCanvas Sprite,
    PixelCanvas BaseSprite,
    PixelCanvas Composite,
    ToneMap Tones,
    GBuffer Buffer,
    OrthoCamera Camera,
    FaceLanding[] Faces)
{
    /// <summary>The board preview's width and height in pixels.</summary>
    public const int BoardSize = 96;

    /// <summary>Renders <paramref name="tier"/> framed for its token, with <paramref name="overrides"/> painted on it.</summary>
    public static TierRender ForToken(
        string unitId,
        Tier tier,
        Source src,
        List<MeshTri> tris,
        IReadOnlyList<PlacedMark> marks,
        LightRig light,
        PaintedOverrides? overrides)
    {
        OrthoCamera fitted = TokenFraming.Fit(tris, src.TokenSize);
        PixelOverrideSet? set = overrides?.ForRender(unitId, $"{tier} token", fitted.Width, fitted.Height);
        return Shade(fitted, set, src, tris, marks, light);
    }

    /// <summary>Renders the board preview, framed on the board's own camera, with <paramref name="overrides"/> painted on it.</summary>
    public static TierRender ForBoard(
        string unitId,
        Source src,
        List<MeshTri> tris,
        IReadOnlyList<PlacedMark> marks,
        LightRig light,
        PaintedOverrides? overrides)
    {
        OrthoCamera fitted = MeshProto.Fit(MeshProto.Points(tris), BoardSize, BoardSize, LadderRow.Margins);
        PixelOverrideSet? set = overrides?.ForRender(unitId, "board preview", fitted.Width, fitted.Height);
        return Shade(fitted, set, src, tris, marks, light);
    }

    private static TierRender Shade(
        OrthoCamera fitted,
        PixelOverrideSet? overrides,
        Source src,
        List<MeshTri> tris,
        IReadOnlyList<PlacedMark> marks,
        LightRig light)
    {
        var r = MeshProto.RenderDetailedWithBase(tris, fitted, src.Look, src.Ao, marks, overrides, light);
        // The shadow is cast through the fitted camera, as every shipped token was baked. The render's own camera may sit
        // up to half a pixel off it, where the face was centred, which the shadow doesn't need.
        return new TierRender(r.Sprite, r.BaseSprite, Token.ComposeFromSprite(r.Sprite, src, tris, fitted), r.Tones, r.Buffer, r.Camera, r.Faces);
    }
}
