using System.Numerics;
using PixelForge.Celestial;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Rendering;
using PixelForge.Scenery;
using PixelForge.Sdf;
using PixelForge.Shading;
using PixelForge.Sky;

namespace PixelForge.Tests;

/// <summary>Skies, celestial bodies and scenery kit: everything renders, deterministically.</summary>
public sealed class SceneryTests
{
    private static readonly SkyTheme Theme = SkyTheme.Create(Rgb.FromHex("#122440"), Rgb.FromHex("#5ff2ff"));

    public static TheoryData<CelestialKind> CelestialKinds() => [.. Enum.GetValues<CelestialKind>()];

    [Fact]
    public void SkyIsOpaqueAndDeterministic()
    {
        PixelCanvas first = SkyPainter.Paint(160, 90, Theme, new SkyGlow(new Vector2(40f, 30f), 24f), 7u);
        PixelCanvas second = SkyPainter.Paint(160, 90, Theme, new SkyGlow(new Vector2(40f, 30f), 24f), 7u);
        Assert.Equal(first.ToRgbaBytes(), second.ToRgbaBytes());
        Assert.Equal(1f, Coverage(first));
    }

    [Fact]
    public void SeedsChangeTheSky()
    {
        var glow = new SkyGlow(new Vector2(40f, 30f), 24f);
        Assert.NotEqual(SkyPainter.Paint(160, 90, Theme, glow, 1u).ToRgbaBytes(), SkyPainter.Paint(160, 90, Theme, glow, 2u).ToRgbaBytes());
    }

    [Theory]
    [MemberData(nameof(CelestialKinds))]
    public void EveryCelestialBodyFillsItsTile(CelestialKind kind)
    {
        PixelCanvas body = CelestialRenderer.Render(kind, 64, TestPalette.Create(), LightRig.Portrait(Rgb.FromHex("#5ff2ff")));
        Assert.InRange(Coverage(body), 0.15f, 0.95f);
    }

    [Fact]
    public void AtmosphereKeepsTransparencyAndPullsTowardHaze()
    {
        var model = new ModelBuilder();
        VistaKit.Tower(model, Vector3.Zero, 0.6f, 4f);
        var camera = new OrthoCamera(new Vector3(0f, 2.5f, 0f), 0f, 10f, 0.1f, 64, 64);
        PixelCanvas layer = SpriteRenderer.Render(model.Build(), camera, TestPalette.Create(), LightRig.Portrait(Rgb.FromHex("#5ff2ff")));
        float before = Coverage(layer);
        AtmospherePass.Apply(layer, new HazeSettings(new Rgb(1f, 1f, 1f), TopAmount: 1f, HorizonAmount: 1f, HorizonRow: 64));
        Assert.Equal(before, Coverage(layer));
        Assert.All(Opaque(layer), p => Assert.Equal(new Rgba32(255, 255, 255, 255), p));
    }

    private static IEnumerable<Rgba32> Opaque(PixelCanvas canvas)
    {
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas[x, y].A > 0)
                {
                    yield return canvas[x, y];
                }
            }
        }
    }

    private static float Coverage(PixelCanvas canvas) => Opaque(canvas).Count() / (float)(canvas.Width * canvas.Height);
}
