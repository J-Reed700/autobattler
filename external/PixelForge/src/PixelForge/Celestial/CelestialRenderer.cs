using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Celestial;

/// <summary>Renders a celestial body as a transparent square sprite, framed nearly head-on.</summary>
public static class CelestialRenderer
{
    private static readonly CameraAngle Angle = new(0f, 6f);
    private static readonly FrameMargins Margins = FrameMargins.Uniform(2);

    public static PixelCanvas Render(CelestialKind kind, int size, ScenePalette palette, LightRig light)
    {
        SdfModel model = CelestialModels.Build(kind);
        OrthoCamera camera = CameraFraming.Fit(model, Angle, size, size, Margins);
        return SpriteRenderer.Render(model, camera, palette, light);
    }
}
