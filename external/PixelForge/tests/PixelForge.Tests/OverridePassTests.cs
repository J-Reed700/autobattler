using PixelForge.Imaging;
using PixelForge.Passes;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>Covers semantic pre/post-outline overrides, delta tone shifts, erase, RGBA blend modes, and anchor bounds safety.</summary>
public sealed class OverridePassTests
{
    [Fact]
    public void PreOutlineSetLetsOutlineAndGlowPassWrapSculptedPixels()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(7, 7);
        var layer = new SemanticOverrideLayer(
            "sem-pre",
            "Add Energy Core",
            OverrideStage.PreOutline,
            Visible: true,
            Locked: false,
            [SemanticOverrideOp.Set(3, 3, ToneKind.Surface, MaterialSlot.Energy, 3)]);
        var overrides = new PixelOverrideSet([layer], []);

        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PreOutline);
        new OutlinePass(palette).Apply(tones);
        new GlowPass(palette).Apply(tones);

        Assert.Equal(new ToneTexel(ToneKind.Surface, MaterialSlot.Energy, 3), tones[3, 3]);
        Assert.Equal(ToneKind.Outline, tones[2, 3].Kind);
        Assert.Equal(MaterialSlot.Energy, tones[2, 3].Material);
        Assert.Equal(ToneKind.Glow, tones[1, 3].Kind);
        Assert.Equal(MaterialSlot.Energy, tones[1, 3].Material);
    }

    [Fact]
    public void PreOutlineEraseCarvesSilhouetteBeforeOutlinePass()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(7, 7);
        for (int y = 2; y <= 4; y++)
        {
            for (int x = 2; x <= 4; x++)
            {
                tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 2);
            }
        }

        var overrides = new PixelOverrideSet(
            [
                new SemanticOverrideLayer(
                    "sem-carve",
                    "Carve Notch",
                    OverrideStage.PreOutline,
                    Visible: true,
                    Locked: false,
                    [SemanticOverrideOp.Erase(3, 2)]),
            ],
            []);

        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PreOutline);
        new OutlinePass(palette).Apply(tones);

        Assert.Equal(ToneKind.Outline, tones[3, 2].Kind);
        Assert.Equal(ToneKind.Empty, tones[3, 1].Kind);
    }

    [Fact]
    public void PostOutlineEditsOverrideOutlineWithoutTriggeringOutlinePassAgain()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(5, 5);
        tones[2, 2] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 2);

        var overrides = new PixelOverrideSet(
            [
                new SemanticOverrideLayer(
                    "sem-post",
                    "Recolor Outline",
                    OverrideStage.PostOutline,
                    Visible: true,
                    Locked: false,
                    [
                        SemanticOverrideOp.Set(2, 1, ToneKind.Outline, MaterialSlot.Gold, 1),
                        SemanticOverrideOp.Set(4, 4, ToneKind.Surface, MaterialSlot.Gold, 3),
                    ]),
            ],
            []);

        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PreOutline);
        new OutlinePass(palette).Apply(tones);
        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PostOutline);

        Assert.Equal(new ToneTexel(ToneKind.Outline, MaterialSlot.Gold, 1), tones[2, 1]);
        Assert.Equal(new ToneTexel(ToneKind.Surface, MaterialSlot.Gold, 3), tones[4, 4]);
        Assert.Equal(ToneKind.Empty, tones[3, 4].Kind);
    }

    [Fact]
    public void DeltaShiftsToneWithinRampBoundsAndSkipsEmptyPixels()
    {
        ScenePalette palette = TestPalette.Create();
        int maxTone = palette[MaterialSlot.Plate].Ramp.Count - 1;
        var tones = new ToneMap(4, 1);
        tones[0, 0] = new ToneTexel(ToneKind.Surface, MaterialSlot.Plate, 1);
        tones[1, 0] = new ToneTexel(ToneKind.Surface, MaterialSlot.Plate, maxTone);
        tones[2, 0] = new ToneTexel(ToneKind.Surface, MaterialSlot.Plate, 0);
        tones[3, 0] = ToneTexel.Empty;

        var overrides = new PixelOverrideSet(
            [
                new SemanticOverrideLayer(
                    "sem-delta",
                    "Ramp Shift",
                    OverrideStage.PostOutline,
                    Visible: true,
                    Locked: false,
                    [
                        SemanticOverrideOp.Delta(0, 0, 1),
                        SemanticOverrideOp.Delta(1, 0, 3),
                        SemanticOverrideOp.Delta(2, 0, -2),
                        SemanticOverrideOp.Delta(3, 0, 1),
                    ]),
            ],
            []);

        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PostOutline);

        Assert.Equal(2, tones[0, 0].Tone);
        Assert.Equal(maxTone, tones[1, 0].Tone);
        Assert.Equal(0, tones[2, 0].Tone);
        Assert.Equal(ToneTexel.Empty, tones[3, 0]);
    }

    [Fact]
    public void HiddenSemanticLayersAndUnknownMaterialsAreSafelyIgnored()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(3, 3);
        tones[1, 1] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 2);

        var hidden = new SemanticOverrideLayer(
            "sem-hidden",
            "Hidden",
            OverrideStage.PreOutline,
            Visible: false,
            Locked: false,
            [SemanticOverrideOp.Erase(1, 1)]);
        var unknownMat = new SemanticOverrideLayer(
            "sem-bad-mat",
            "Unstyled",
            OverrideStage.PreOutline,
            Visible: true,
            Locked: false,
            [SemanticOverrideOp.Set(1, 1, ToneKind.Surface, (MaterialSlot)999, 1)]);

        var overrides = new PixelOverrideSet([hidden, unknownMat], []);
        Assert.False(overrides.HasSemanticStage(OverrideStage.PostOutline));
        Assert.True(overrides.HasSemanticStage(OverrideStage.PreOutline));

        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PreOutline);

        Assert.Equal(new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 2), tones[1, 1]);
    }

    [Fact]
    public void ApplyRgbaSupportsNormalMultiplyAddAndOpacityOrdering()
    {
        var canvas = new PixelCanvas(4, 2);
        canvas[0, 0] = new Rgba32(100, 100, 100, 255);
        canvas[1, 0] = new Rgba32(200, 100, 50, 255);
        canvas[2, 0] = new Rgba32(100, 200, 150, 255);
        canvas[3, 0] = Rgba32.Transparent;

        var normalHalf = new RgbaOverrideLayer(
            "rgba-1",
            "Normal Half",
            Visible: true,
            Locked: false,
            Opacity: 0.5f,
            RgbaBlendMode.Normal,
            [
                new RgbaOverridePixel(0, 0, new Rgba32(200, 0, 100, 255)),
                new RgbaOverridePixel(3, 0, new Rgba32(50, 100, 150, 255)),
            ]);
        var multiply = new RgbaOverrideLayer(
            "rgba-2",
            "Multiply",
            Visible: true,
            Locked: false,
            Opacity: 1f,
            RgbaBlendMode.Multiply,
            [new RgbaOverridePixel(1, 0, new Rgba32(128, 255, 0, 255))]);
        var add = new RgbaOverrideLayer(
            "rgba-3",
            "Add",
            Visible: true,
            Locked: false,
            Opacity: 1f,
            RgbaBlendMode.Add,
            [new RgbaOverridePixel(2, 0, new Rgba32(80, 100, 200, 255))]);
        var hidden = new RgbaOverrideLayer(
            "rgba-hidden",
            "Hidden",
            Visible: false,
            Locked: false,
            Opacity: 1f,
            RgbaBlendMode.Normal,
            [new RgbaOverridePixel(0, 0, new Rgba32(0, 0, 0, 255))]);

        var overrides = new PixelOverrideSet([], [normalHalf, multiply, add, hidden]);
        Assert.True(overrides.HasVisibleRgbaLayers);

        OverridePass.ApplyRgba(canvas, overrides);

        Assert.InRange(canvas[0, 0].R, 148, 152);
        Assert.InRange(canvas[0, 0].G, 48, 52);
        Assert.Equal(255, canvas[0, 0].A);

        Assert.InRange(canvas[1, 0].R, 99, 102);
        Assert.Equal(100, canvas[1, 0].G);
        Assert.Equal(0, canvas[1, 0].B);

        Assert.Equal(180, canvas[2, 0].R);
        Assert.Equal(255, canvas[2, 0].G);
        Assert.Equal(255, canvas[2, 0].B);

        Assert.Equal(50, canvas[3, 0].R);
        Assert.InRange(canvas[3, 0].A, 126, 130);
    }

    [Fact]
    public void AnchorOffsetShiftsCoordinatesAndClipsOutOfBoundsSafely()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(4, 4);
        var sprite = new PixelCanvas(4, 4);

        var overrides = new PixelOverrideSet(
            [
                new SemanticOverrideLayer(
                    "sem-offset",
                    "Offset Ops",
                    OverrideStage.PreOutline,
                    Visible: true,
                    Locked: false,
                    [
                        SemanticOverrideOp.Set(1, 1, ToneKind.Surface, MaterialSlot.Gold, 2),
                        SemanticOverrideOp.Set(-1, 0, ToneKind.Surface, MaterialSlot.Gold, 2),
                        SemanticOverrideOp.Set(3, 3, ToneKind.Surface, MaterialSlot.Gold, 2),
                    ]),
            ],
            [
                new RgbaOverrideLayer(
                    "rgba-offset",
                    "Offset Pixels",
                    Visible: true,
                    Locked: false,
                    Opacity: 1f,
                    RgbaBlendMode.Normal,
                    [
                        new RgbaOverridePixel(1, 1, new Rgba32(255, 240, 120, 255)),
                        new RgbaOverridePixel(0, 0, new Rgba32(255, 0, 0, 255)),
                        new RgbaOverridePixel(3, 2, new Rgba32(0, 255, 0, 255)),
                    ]),
            ]);

        (int Dx, int Dy) offset = (2, -1);
        OverridePass.ApplySemantic(tones, palette, overrides, OverrideStage.PreOutline, offset);
        OverridePass.ApplyRgba(sprite, overrides, offset);

        Assert.Equal(new ToneTexel(ToneKind.Surface, MaterialSlot.Gold, 2), tones[3, 0]);
        Assert.Equal(new Rgba32(255, 240, 120, 255), sprite[3, 0]);
        Assert.Equal(Rgba32.Transparent, sprite[0, 0]);
        Assert.Equal(Rgba32.Transparent, sprite[3, 2]);
    }

    [Fact]
    public void NullOrEmptyOverrideSetIsANoOp()
    {
        ScenePalette palette = TestPalette.Create();
        var tones = new ToneMap(2, 2);
        tones[0, 0] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 1);
        var sprite = new PixelCanvas(2, 2);
        sprite[0, 0] = new Rgba32(10, 20, 30, 255);

        OverridePass.ApplySemantic(tones, palette, null, OverrideStage.PreOutline);
        OverridePass.ApplySemantic(tones, palette, PixelOverrideSet.Empty, OverrideStage.PostOutline);
        OverridePass.ApplyRgba(sprite, null);
        OverridePass.ApplyRgba(sprite, PixelOverrideSet.Empty);

        Assert.True(PixelOverrideSet.Empty.IsEmpty);
        Assert.Equal(new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 1), tones[0, 0]);
        Assert.Equal(new Rgba32(10, 20, 30, 255), sprite[0, 0]);
    }
}
