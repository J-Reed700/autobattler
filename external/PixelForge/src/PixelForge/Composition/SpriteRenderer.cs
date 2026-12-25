using PixelForge.Imaging;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Composition;

/// <summary>
/// The full 3D-to-pixel-art pipeline: raymarch to a G-buffer, cel-shade into palette tones, draw interior
/// lines, clean orphans, project depth-tested stamps, add selout silhouette and glow, then resolve to pixels.
/// </summary>
public static class SpriteRenderer
{
    public static PixelCanvas Render(SdfModel model, OrthoCamera camera, ScenePalette palette, LightRig light) =>
        Render(model, camera, palette, light, new SpriteRenderOptions(MarchSettings.Standard));

    public static PixelCanvas Render(SdfModel model, OrthoCamera camera, ScenePalette palette, LightRig light, MarchSettings settings) =>
        Render(model, camera, palette, light, new SpriteRenderOptions(settings));

    public static PixelCanvas Render(SdfModel model, OrthoCamera camera, ScenePalette palette, LightRig light, SpriteRenderOptions options) =>
        RenderWithTones(model, camera, palette, light, options).Canvas;

    public static (PixelCanvas Canvas, ToneMap Tones) RenderWithTones(
        SdfModel model,
        OrthoCamera camera,
        ScenePalette palette,
        LightRig light,
        MarchSettings? settings = null) =>
        RenderWithTones(model, camera, palette, light, new SpriteRenderOptions(settings));

    public static (PixelCanvas Canvas, ToneMap Tones) RenderWithTones(
        SdfModel model,
        OrthoCamera camera,
        ScenePalette palette,
        LightRig light,
        SpriteRenderOptions? options)
    {
        ArgumentNullException.ThrowIfNull(camera);
        ArgumentNullException.ThrowIfNull(palette);
        ArgumentNullException.ThrowIfNull(light);
        SpriteRenderOptions opts = options ?? new SpriteRenderOptions(MarchSettings.Standard);
        GBuffer buffer = RenderGBuffer(model, camera, light, opts.March);
        ToneMap tones = new CelShader(palette, light, camera.Forward).Shade(buffer);
        EdgeLinePass.Standard(camera.PixelWorldSize).Apply(buffer, tones, palette);
        OrphanCleanupPass.Apply(tones);
        LineThinningPass.Apply(tones, palette);
        if (!opts.Stamps.IsDefaultOrEmpty)
        {
            StampPass.Apply(buffer, camera, tones, palette, opts.Stamps);
        }

        new OutlinePass(palette).Apply(tones);
        new GlowPass(palette).Apply(tones);
        return (new ToneResolver(palette, light).Resolve(tones), tones);
    }

    /// <summary>Raymarches only the G-buffer (depth, normals, material, group id) for inspection or custom passes.</summary>
    public static GBuffer RenderGBuffer(
        SdfModel model,
        OrthoCamera camera,
        LightRig light,
        MarchSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(camera);
        ArgumentNullException.ThrowIfNull(light);
        return new Raymarcher(model, settings ?? MarchSettings.Standard, light.ToKey).Render(camera);
    }
}
