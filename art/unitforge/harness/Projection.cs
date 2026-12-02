using System.Numerics;
using PixelForge.Rendering;

/// <summary>World-to-pixel mapping through an orthographic camera, shared by the token and board composers.</summary>
public static class Projection
{
    /// <summary>The pixel-space position of a world point (x right, y down, pixel centres on integers).</summary>
    public static Vector2 Project(OrthoCamera cam, Vector3 p)
    {
        Vector3 d = p - cam.Target;
        return new((Vector3.Dot(d, cam.Right) / cam.PixelWorldSize) + (cam.Width * 0.5f) - 0.5f,
                   (cam.Height * 0.5f) - (Vector3.Dot(d, cam.Up) / cam.PixelWorldSize) - 0.5f);
    }
}
