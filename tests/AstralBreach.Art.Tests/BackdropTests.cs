using AstralBreach.Art.Backdrops;
using PixelForge.Imaging;
using PixelForge.Scenery;

namespace AstralBreach.Art.Tests;

public sealed class BackdropTests
{
    public static TheoryData<string> Keys() => [.. BackdropRenderer.KnownKeys];

    [Theory]
    [MemberData(nameof(Keys))]
    public void EveryLayerIsSixteenByNine(string key)
    {
        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        foreach (PixelCanvas layer in new[] { backdrop.Sky, backdrop.Far, backdrop.Near })
        {
            Assert.Equal((BackdropRenderer.NativeWidth, BackdropRenderer.NativeHeight), (layer.Width, layer.Height));
        }
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void SkyAndFlattenedImageAreFullyOpaque(string key)
    {
        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        Assert.Equal(1f, Coverage(backdrop.Sky));
        Assert.Equal(1f, Coverage(backdrop.Flatten()));
    }

    /// <summary>The foreground frames the edges and leaves the sky open, so the parallax layers actually show through.</summary>
    [Theory]
    [MemberData(nameof(Keys))]
    public void DepthLayersLeaveTheSkyOpen(string key)
    {
        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        Assert.InRange(Coverage(backdrop.Far), 0.1f, 0.75f);
        Assert.InRange(Coverage(backdrop.Near), 0.1f, 0.6f);
    }

    [Fact]
    public void RenderingIsDeterministic()
    {
        Assert.Equal(BackdropRenderer.Render("bg_void_market").Flatten().ToRgbaBytes(), BackdropRenderer.Render("bg_void_market").Flatten().ToRgbaBytes());
    }

    [Fact]
    public void EveryBackdropIsDistinct()
    {
        var images = BackdropRenderer.KnownKeys.Select(k => Convert.ToBase64String(BackdropRenderer.Render(k).Flatten().ToRgbaBytes())).ToList();
        Assert.Equal(images.Count, images.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void UnknownKeyFailsLoudly()
    {
        Assert.False(BackdropRenderer.IsKnown("bg_nowhere"));
        Assert.Throws<KeyNotFoundException>(() => BackdropRenderer.Render("bg_nowhere"));
    }

    private static float Coverage(PixelCanvas canvas)
    {
        int opaque = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                opaque += canvas[x, y].A > 0 ? 1 : 0;
            }
        }

        return opaque / (float)(canvas.Width * canvas.Height);
    }
}
