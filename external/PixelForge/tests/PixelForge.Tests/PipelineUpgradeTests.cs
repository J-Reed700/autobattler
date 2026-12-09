using System.Numerics;
using PixelForge.Palette;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>Covers 3-tier selout, OKLCH ink shifts, parity L-corner thinning, 4-band emissives, zero-speckle metal glints, internal depth rim, and blue-noise dithering.</summary>
public sealed class PipelineUpgradeTests
{
    [Fact]
    public void OutlinePassProducesThreeTiersAndToneResolverPreservesChroma()
    {
        ScenePalette basePalette = TestPalette.Create();
        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            styles[slot] = basePalette[slot];
        }

        styles[MaterialSlot.Gold] = SurfaceStyle.Satin(Rgb.FromHex("#f2b632"));
        var palette = new ScenePalette(styles, Rgb.FromHex("#0c0a14"));

        var tones = new ToneMap(7, 5);
        tones[1, 2] = new ToneTexel(ToneKind.Surface, MaterialSlot.Gold, 1);
        tones[2, 2] = new ToneTexel(ToneKind.Surface, MaterialSlot.Gold, 3);
        tones[3, 2] = new ToneTexel(ToneKind.Surface, MaterialSlot.Gold, 4);

        new OutlinePass(palette).Apply(tones);

        Assert.Equal(0, tones[1, 1].Tone);
        Assert.Equal(1, tones[2, 1].Tone);
        Assert.Equal(2, tones[3, 1].Tone);

        var resolver = new ToneResolver(palette, LightRig.Portrait(Rgb.FromHex("#5ff2ff")));
        Oklch out0 = Oklch.FromRgb(resolver.ColorOf(tones[1, 1]));
        Oklch out1 = Oklch.FromRgb(resolver.ColorOf(tones[2, 1]));
        Oklch out2 = Oklch.FromRgb(resolver.ColorOf(tones[3, 1]));

        Assert.True(out2.L > out1.L && out1.L > out0.L);
        Assert.True(out1.C > 0.04f);
    }

    [Fact]
    public void LineThinningParityPreservesConnectivityOnTwoByTwoInnerLineBlock()
    {
        var tones = new ToneMap(6, 6);
        for (int y = 0; y < 6; y++)
        {
            for (int x = 0; x < 6; x++)
            {
                tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 3);
            }
        }

        tones[1, 2] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        tones[2, 2] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        tones[2, 3] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        tones[3, 3] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);

        LineThinningPass.Apply(tones);

        // Both endpoints remain connected via 8-neighbourhood.
        Assert.Equal(ToneKind.InnerLine, tones[1, 2].Kind);
        Assert.Equal(ToneKind.InnerLine, tones[3, 3].Kind);
        bool connectedThroughTwoTwo = tones[2, 2].Kind == ToneKind.InnerLine || tones[2, 3].Kind == ToneKind.InnerLine;
        Assert.True(connectedThroughTwoTwo);
    }

    [Fact]
    public void OrphanCleanupRemovesHighContrastSinglePixelSpeckle()
    {
        var tones = new ToneMap(3, 3);
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Plate, 4);
            }
        }

        tones[1, 1] = new ToneTexel(ToneKind.Surface, MaterialSlot.Plate, 1);
        OrphanCleanupPass.Apply(tones);
        Assert.Equal(4, tones[1, 1].Tone);
    }

    [Fact]
    public void CelShaderRendersThreeEmissiveBandsAndSmoothsIsolatedEmissivePixel()
    {
        ScenePalette basePalette = TestPalette.Create();
        var styles = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>())
        {
            styles[slot] = basePalette[slot];
        }

        styles[MaterialSlot.Plate] = SurfaceStyle.Metal(Rgb.FromHex("#9aa8b8"));
        var palette = new ScenePalette(styles, Rgb.FromHex("#0c0a14"));
        LightRig light = LightRig.Portrait(Rgb.FromHex("#5ff2ff"));
        Vector3 forward = Vector3.Normalize(new Vector3(0f, 0f, -1f));
        Vector3 toViewer = -forward;

        var buffer = new GBuffer(6, 5);
        Vector3 half = Vector3.Normalize(light.ToKey + toViewer);

        // 3 emissive facings across 2x1+ patches -> 3 distinct ramp tones
        float[] dots = [0.95f, 0.95f, 0.60f, 0.60f, 0.15f, 0.15f];
        for (int x = 0; x < 6; x++)
        {
            float nz = dots[x];
            float nx = MathF.Sqrt(MathF.Max(0f, 1f - (nz * nz)));
            buffer[x, 0] = new GBufferTexel(true, 1f, Vector3.Zero, new Vector3(nx, 0f, nz), MaterialSlot.Energy, 1f, 1f);
        }

        // Single isolated high emissive pixel surrounded by mid emissive pixels -> must snap cleanly
        for (int y = 2; y <= 4; y++)
        {
            for (int x = 0; x <= 2; x++)
            {
                float nz = (x == 1 && y == 3) ? 0.95f : 0.60f;
                float nx = MathF.Sqrt(MathF.Max(0f, 1f - (nz * nz)));
                buffer[x, y] = new GBufferTexel(true, 1f, Vector3.Zero, new Vector3(nx, 0f, nz), MaterialSlot.Energy, 1f, 1f);
            }
        }

        // Single isolated metallic glint candidate -> must be suppressed to Surface
        buffer[5, 4] = new GBufferTexel(true, 1f, Vector3.Zero, half, MaterialSlot.Plate, 1f, 1f);

        ToneMap tones = new CelShader(palette, light, forward).Shade(buffer);
        Assert.True(tones[0, 0].Tone > tones[2, 0].Tone);
        Assert.True(tones[2, 0].Tone > tones[4, 0].Tone);
        Assert.Equal(tones[0, 2].Tone, tones[1, 3].Tone);
        Assert.Equal(ToneKind.Surface, tones[5, 4].Kind);
    }

    [Fact]
    public void CelShaderEmitsInternalDepthJumpRimWhenEnabled()
    {
        ScenePalette palette = TestPalette.Create();
        LightRig light = LightRig.Portrait(Rgb.FromHex("#5ff2ff"));
        Vector3 forward = Vector3.Normalize(new Vector3(0f, 0f, -1f));

        var buffer = new GBuffer(4, 4);
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                float depth = x <= 1 ? 1.0f : 3.0f;
                buffer[x, y] = new GBufferTexel(true, depth, new Vector3(x, y, -depth), light.ToRim, MaterialSlot.Armor, 1f, 1f);
            }
        }

        ToneMap tones = new CelShader(palette, light, forward, internalRimDepthJump: 0.5f).Shade(buffer);
        Assert.Equal(ToneKind.Rim, tones[1, 1].Kind);
    }

    [Fact]
    public void BlueNoiseDitherIsValidPermutationWithinUnitRange()
    {
        var seen = new HashSet<int>();
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float t = BlueNoiseDither.Threshold(x, y);
                Assert.InRange(t, 0f, 1f);
                Assert.True(t > 0f && t < 1f);
                int bucket = (int)MathF.Floor(t * 256f);
                Assert.True(seen.Add(bucket));
            }
        }

        Assert.Equal(256, seen.Count);
    }
}
