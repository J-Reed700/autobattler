using System.Net;
using System.Text.Json;
using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.Tests.Hosting;

/// <summary>Paints tiers for, and reads back, renders made through a <see cref="StudioTestHost"/>.</summary>
internal static class StudioRenders
{
    /// <summary>A tier painted on a canvas <paramref name="width"/> by <paramref name="height"/>: one opaque pixel of <paramref name="paint"/> at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public static object PaintedTier(int width, int height, int x, int y, (int R, int G, int B) paint) => new
    {
        canvasSize = new[] { width, height },
        semanticLayers = Array.Empty<object>(),
        rgbaLayers = new[]
        {
            new
            {
                id = "rgba-1",
                name = "Polish",
                visible = true,
                locked = false,
                opacity = 1f,
                blendMode = "normal",
                pixels = new[] { new { x, y, rgba = $"#{paint.R:x2}{paint.G:x2}{paint.B:x2}ff" } },
            },
        },
    };

    /// <summary>The <paramref name="channel"/> image of the frame a successful <c>/api/render</c> response names.</summary>
    public static async Task<RgbaImage> FrameOfAsync(StudioTestHost host, HttpResponseMessage render, string channel)
    {
        Assert.Equal(HttpStatusCode.OK, render.StatusCode);
        using JsonDocument doc = JsonDocument.Parse(await render.Content.ReadAsStringAsync());
        return await FetchPngAsync(host, doc.RootElement.GetProperty("frameId").GetString()!, channel);
    }

    /// <summary>The <paramref name="channel"/> image of frame <paramref name="frameId"/>, at its native size.</summary>
    public static async Task<RgbaImage> FetchPngAsync(StudioTestHost host, string frameId, string channel)
    {
        HttpResponseMessage png = await host.Client.GetAsync($"/api/render/{frameId}/png?scale=1&channel={channel}");
        Assert.Equal(HttpStatusCode.OK, png.StatusCode);
        return RawPngCodec.Decode(await png.Content.ReadAsByteArrayAsync());
    }

    /// <summary>The error message a refused request carries.</summary>
    public static async Task<string> ErrorOf(HttpResponseMessage response)
    {
        using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("error").GetString()!;
    }

    /// <summary>The colour of the pixel at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public static (int R, int G, int B, int A) Pixel(RgbaImage image, int x, int y)
    {
        int i = ((y * image.Width) + x) * 4;
        return (image.Data[i], image.Data[i + 1], image.Data[i + 2], image.Data[i + 3]);
    }
}
