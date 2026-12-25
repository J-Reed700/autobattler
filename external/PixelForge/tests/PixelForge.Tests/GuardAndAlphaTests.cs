using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Scenery;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>Covers fail-loud guards, indexer bounds checks, alpha preservation, and shared math helpers.</summary>
public sealed class GuardAndAlphaTests
{
    [Fact]
    public void GBufferAndToneMapIndexersThrowInsteadOfAliasingRows()
    {
        var gbuf = new GBuffer(4, 3);
        Assert.Throws<ArgumentOutOfRangeException>(() => gbuf[4, 0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => gbuf[-1, 1]);
        Assert.Throws<ArgumentOutOfRangeException>(() => gbuf[0, 3] = GBufferTexel.Miss);

        var tones = new ToneMap(4, 3);
        Assert.Throws<ArgumentOutOfRangeException>(() => tones[4, 0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => tones[0, -1]);
        Assert.Throws<ArgumentOutOfRangeException>(() => tones[0, 3] = ToneTexel.Empty);
    }

    [Fact]
    public void AtmospherePassPreservesAlphaAndRejectsMismatchedDimensions()
    {
        var layer = new PixelCanvas(2, 2);
        layer[0, 0] = new Rgba32(100, 120, 140, 123);
        var haze = new HazeSettings(new Rgb(1f, 1f, 1f), TopAmount: 0.5f, HorizonAmount: 0.5f, HorizonRow: 2);

        AtmospherePass.Apply(layer, haze);
        Assert.Equal(123, layer[0, 0].A);

        var wrongTones = new ToneMap(3, 2);
        Assert.Throws<ArgumentException>(() => AtmospherePass.Apply(layer, wrongTones, TestPalette.Create(), haze));
        Assert.Throws<ArgumentOutOfRangeException>(() => AtmospherePass.Apply(layer, haze with { TopAmount = 1.5f }));
        Assert.Throws<ArgumentOutOfRangeException>(() => AtmospherePass.Apply(layer, haze with { EmissiveScale = -0.1f }));
    }

    [Fact]
    public void EngineTypesRejectInvalidArgumentsLoudly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrthoCamera(Vector3.Zero, 0f, 0f, 0f, 8, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrthoCamera(Vector3.Zero, 0f, 0f, float.NaN, 8, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrthoCamera(Vector3.Zero, 0f, 0f, 0.1f, 0, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => SerpentSkeleton.Solve(1f, SerpentPose.CoiledRear with { Segments = 3 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ShellShape(new SphereShape(1f), -0.1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => PixelStamp.FromEyes(Vector3.Zero, new EyeSpec { EyeWidth = 9 }));

        var canvas = new PixelCanvas(2, 2);
        var badLayer = new RgbaOverrideLayer("bad", "Bad", true, false, 1.5f, RgbaBlendMode.Normal, [new RgbaOverridePixel(0, 0, Rgba32.Transparent)]);
        Assert.Throws<ArgumentOutOfRangeException>(() => OverridePass.ApplyRgba(canvas, new PixelOverrideSet([], [badLayer])));
    }

    [Fact]
    public void ShortestHueDeltaWrapsAcrossZero()
    {
        Assert.Equal(20f, Oklch.ShortestHueDelta(350f, 10f), 3);
        Assert.Equal(-20f, Oklch.ShortestHueDelta(10f, 350f), 3);
        Assert.Equal(0f, Oklch.ShortestHueDelta(120f, 120f), 3);
    }

    [Fact]
    public void DeformedShapeRejectsUnknownDeformKind()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeformedShape(new SphereShape(1f), (DeformKind)999, 1f));
    }
}
