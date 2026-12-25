using System.Numerics;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Scenery;
using PixelForge.Sdf;
using PixelForge.Shading;
using PixelForge.Sky;

namespace PixelForge.Tests;

/// <summary>Covers Porter-Duff canvas compositing, flip/clone, emissive line/haze protection and sky edge cases.</summary>
public sealed class CanvasAndPassTests
{
    [Fact]
    public void BlitCompositesSemiTransparentPixelsOverBackground()
    {
        var dst = new PixelCanvas(2, 2);
        dst[0, 0] = new Rgba32(0, 0, 200, 255);
        var src = new PixelCanvas(2, 2);
        src[0, 0] = new Rgba32(200, 0, 0, 128);

        dst.Blit(src, 0, 0);
        Assert.InRange(dst[0, 0].R, 95, 105);
        Assert.InRange(dst[0, 0].B, 95, 105);
        Assert.Equal(255, dst[0, 0].A);
    }

    [Fact]
    public void FlipHorizontalMirrorsAndCloneCopiesIndependently()
    {
        var canvas = new PixelCanvas(3, 1);
        canvas[0, 0] = new Rgba32(255, 0, 0, 255);
        PixelCanvas flipped = canvas.FlipHorizontal();
        PixelCanvas clone = canvas.Clone();
        clone[0, 0] = Rgba32.Transparent;

        Assert.Equal(new Rgba32(255, 0, 0, 255), flipped[2, 0]);
        Assert.Equal(new Rgba32(255, 0, 0, 255), canvas[0, 0]);
    }

    [Fact]
    public void EdgeLinePassLeavesEmissivePixelsClean()
    {
        SdfModel model = new ModelBuilder()
            .Add(new RoundBoxShape(new Vector3(0.5f, 0.5f, 0.2f), 0.05f), Vector3.Zero, MaterialSlot.Energy)
            .Add(new SphereShape(0.3f), new Vector3(0f, 0f, 0.45f), MaterialSlot.Armor)
            .Build();
        ScenePalette palette = TestPalette.Create();
        LightRig light = LightRig.Portrait(Rgb.FromHex("#5ff2ff"));
        OrthoCamera camera = CameraFraming.Fit(model, CameraAngle.ThreeQuarter, 48, 48, FrameMargins.Uniform(4));
        GBuffer buffer = new Raymarcher(model, MarchSettings.Standard, light.ToKey).Render(camera);
        ToneMap tones = new CelShader(palette, light, camera.Forward).Shade(buffer);
        EdgeLinePass.Standard(camera.PixelWorldSize).Apply(buffer, tones, palette);

        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel texel = tones[x, y];
                if (texel.IsBody && texel.Material == MaterialSlot.Energy)
                {
                    Assert.NotEqual(ToneKind.InnerLine, texel.Kind);
                }
            }
        }
    }

    [Fact]
    public void EmissiveAtmospherePreservesGlowBetterThanMatteStone()
    {
        SdfModel model = new ModelBuilder()
            .Add(new RoundBoxShape(new Vector3(1.2f, 1.2f, 0.2f), 0f), new Vector3(-1.3f, 0f, 0f), MaterialSlot.Stone)
            .Add(new RoundBoxShape(new Vector3(1.2f, 1.2f, 0.2f), 0f), new Vector3(1.3f, 0f, 0f), MaterialSlot.Lava)
            .Build();
        ScenePalette palette = TestPalette.Create();
        LightRig light = LightRig.Portrait(Rgb.FromHex("#ff7a1a"));
        var camera = new OrthoCamera(Vector3.Zero, 0f, 0f, 0.1f, 64, 64);
        (PixelCanvas canvas, ToneMap tones) = SpriteRenderer.RenderWithTones(model, camera, palette, light);
        var haze = new Rgb(0f, 0f, 0f);
        AtmospherePass.Apply(canvas, tones, palette, new HazeSettings(haze, TopAmount: 1f, HorizonAmount: 1f, HorizonRow: 64, EmissiveScale: 0f));

        Assert.Equal(new Rgba32(0, 0, 0, 255), canvas[20, 32]);
        Assert.True(canvas[44, 32].R > 100);
    }

    [Fact]
    public void SkyPainterHandlesSmallCanvasesAndZeroRadiusGlow()
    {
        SkyTheme theme = SkyTheme.Create(Rgb.FromHex("#122440"), Rgb.FromHex("#5ff2ff"));
        PixelCanvas tiny = SkyPainter.Paint(4, 4, theme, new SkyGlow(Vector2.Zero, 0f), 1u);
        Assert.Equal(4, tiny.Width);
        Assert.Equal(255, tiny[0, 0].A);
    }

    [Fact]
    public void OrphanCleanupRemovesIsolatedInnerLineDots()
    {
        var tones = new ToneMap(3, 3);
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 3);
            }
        }

        tones[1, 1] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        OrphanCleanupPass.Apply(tones);
        Assert.Equal(ToneKind.Surface, tones[1, 1].Kind);
        Assert.Equal(3, tones[1, 1].Tone);
    }

    [Fact]
    public void CameraProjectRoundTripsAndStampRespectsDepthOcclusion()
    {
        SdfModel plate = new ModelBuilder()
            .Add(new RoundBoxShape(new Vector3(0.6f, 0.6f, 0.1f), 0.02f), Vector3.Zero, MaterialSlot.Plate)
            .Add(new RoundBoxShape(new Vector3(0.2f, 0.6f, 0.1f), 0.02f), new Vector3(0f, 0f, 0.35f), MaterialSlot.Armor)
            .Build();
        var camera = new OrthoCamera(Vector3.Zero, 0f, 0f, 0.04f, 48, 48);
        (float px, float py, _) = camera.Project(new Vector3(0f, 0f, 0.1f));
        Assert.InRange(px, 23f, 25f);
        Assert.InRange(py, 23f, 25f);

        ScenePalette palette = TestPalette.Create();
        LightRig light = LightRig.Portrait(Rgb.FromHex("#5ff2ff"));
        PixelStamp occluded = StampLibrary.ChevronEmblem(new Vector3(0f, 0f, 0.10f), MaterialSlot.Energy);
        PixelStamp front = StampLibrary.ChevronEmblem(new Vector3(0.4f, 0f, 0.12f), MaterialSlot.Energy);
        (PixelCanvas _, ToneMap tones) = SpriteRenderer.RenderWithTones(
            plate,
            camera,
            palette,
            light,
            new SpriteRenderOptions(MarchSettings.Standard, [occluded, front]));

        Assert.NotEqual(MaterialSlot.Energy, tones[24, 24].Material);
        Assert.Equal(MaterialSlot.Abyss, tones[34, 24].Material);
        Assert.Equal(MaterialSlot.Energy, tones[34, 23].Material);
    }

    [Fact]
    public void PortraitComposerRendersAllBackdropStylesWithGroundShadow()
    {
        var sprite = new PixelCanvas(32, 32);
        sprite[16, 24] = new Rgba32(200, 200, 200, 255);
        foreach (PixelForge.Composition.PortraitBackdropStyle style in Enum.GetValues<PixelForge.Composition.PortraitBackdropStyle>())
        {
            PixelCanvas composed = PixelForge.Composition.PortraitComposer.Compose(
                sprite,
                Rgb.FromHex("#122440"),
                Rgb.FromHex("#5ff2ff"),
                style,
                groundShadow: true);
            Assert.Equal(32, composed.Width);
            Assert.Equal(255, composed[0, 0].A);
        }
    }
}
