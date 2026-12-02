using System.Numerics;
using PixelForge.Rendering;

/// <summary>
/// Frames a render on its face: shifts the camera sideways by under half a pixel so the first symmetric face stamp's centre
/// line runs down the middle of a pixel column. A head turned square to the camera then rasterises as symmetric as its
/// stamp, so a helm's rim, a hood's edge and a beard fall on matching pixels either side instead of one pixel wider on the
/// side the centre line leaned toward.
/// </summary>
public static class FaceAlign
{
    /// <summary><paramref name="cam"/>, moved so the face in <paramref name="marks"/> lands centred on a pixel column.</summary>
    public static OrthoCamera Centred(OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        if (marks.FirstOrDefault(m => m.Draw.Near.Symmetric) is not { } face) return cam;
        float x = (Vector3.Dot(face.At - cam.Target, cam.Right) / cam.PixelWorldSize) + (cam.Width * 0.5f);
        float off = x - MathF.Floor(x) - 0.5f;
        return cam with { Target = cam.Target + (cam.Right * (off * cam.PixelWorldSize)) };
    }
}
