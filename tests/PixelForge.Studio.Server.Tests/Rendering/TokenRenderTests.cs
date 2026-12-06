using System.Collections.Immutable;
using System.Net;
using System.Text.Json;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.Tests.Hosting;

namespace PixelForge.Studio.Server.Tests.Rendering;

/// <summary>
/// The Studio paints on the render the Godot bake ships, and an override applies only to a render of the canvas it was painted on.
/// These run the real harness against a temporary repo tree, so no live override file is read or written.
/// </summary>
public sealed class TokenRenderTests
{
    private const string UnitId = "rift_hound";
    private const string UnitsTxt = "u:rift_hound:Idle:0.2:-28\n";
    private const int PaintX = 100;
    private const int PaintY = 90;
    private const int BoardPaintX = 40;
    private const int BoardPaintY = 36;
    private const string BoardTier = "board";
    private const string BoardKey = "board_96";
    private static readonly ImmutableArray<string> Tiers = ["standard", "elite", "champion"];

    /// <summary>With procedural tweaks saved, each tier's Studio composite equals its baked token and its final sprite equals its baked cutout, byte for byte.</summary>
    [Fact]
    public async Task StudioCompositeEqualsBakedTokenForEveryTier()
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        await SaveOverridesAsync(host, tiers: []);
        await ExportAsync(host);

        foreach (string tier in Tiers)
        {
            RgbaImage studio = await RenderAsync(host, tier, "composite");
            RgbaImage baked = Baked(host, tier);
            Assert.Equal((baked.Width, baked.Height), (studio.Width, studio.Height));
            Assert.True(baked.Data.AsSpan().SequenceEqual(studio.Data), $"The Studio's {tier} composite differs from its baked token.");

            RgbaImage studioCutout = await RenderAsync(host, tier, "final");
            RgbaImage bakedCutout = BakedCutout(host, tier);
            Assert.Equal((bakedCutout.Width, bakedCutout.Height), (studioCutout.Width, studioCutout.Height));
            Assert.True(bakedCutout.Data.AsSpan().SequenceEqual(studioCutout.Data), $"The Studio's {tier} sprite differs from its baked cutout.");
        }
    }

    /// <summary>A pixel painted on each tier's own canvas lands on that tier's Studio render, baked token, and baked cutout, and in no other tier's.</summary>
    [Fact]
    public async Task OverridesPaintedOnEachTokenCanvasShowInRenderAndBake()
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        Dictionary<string, object> painted = [];
        foreach (string tier in Tiers)
        {
            RgbaImage render = await RenderAsync(host, tier, "final");
            painted[tier] = StudioRenders.PaintedTier(render.Width, render.Height, PaintX, PaintY, PaintOf(tier));
        }

        await SaveOverridesAsync(host, painted);
        await ExportAsync(host);

        foreach (string tier in Tiers)
        {
            (int r, int g, int b) = PaintOf(tier);
            Assert.Equal((r, g, b, 0xff), StudioRenders.Pixel(await RenderAsync(host, tier, "final"), PaintX, PaintY));
            Assert.Equal((r, g, b, 0xff), StudioRenders.Pixel(Baked(host, tier), PaintX, PaintY));
            Assert.Equal((r, g, b, 0xff), StudioRenders.Pixel(BakedCutout(host, tier), PaintX, PaintY));
        }
    }

    /// <summary>
    /// Overrides painted on a canvas that differs from the render in either dimension are refused with a 400 naming the unit,
    /// the tier and both sizes, so nothing is painted shifted. The unit's other tiers still render, and the bake refuses them
    /// with the same 400.
    /// </summary>
    [Theory]
    [InlineData("standard", 1, 0)]
    [InlineData("elite", 0, 1)]
    [InlineData("champion", 1, 1)]
    public async Task OverridesPaintedOnAnotherCanvasAreRefusedByRenderAndBake(string tier, int narrower, int shorter)
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        RgbaImage render = await RenderAsync(host, tier, "final");
        int width = render.Width - narrower;
        int height = render.Height - shorter;
        await SaveOverridesAsync(host, new Dictionary<string, object> { [tier] = StudioRenders.PaintedTier(width, height, PaintX, PaintY, PaintOf(tier)) });

        HttpResponseMessage refused = await PostRenderAsync(host, tier);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        string error = await StudioRenders.ErrorOf(refused);
        Assert.Contains(UnitId, error);
        Assert.Contains($"{tier} token", error, StringComparison.OrdinalIgnoreCase);
        Assert.Contains($"{width}x{height}", error);
        Assert.EndsWith($"the render is {render.Width}x{render.Height}.", error, StringComparison.Ordinal);

        Assert.Equal(HttpStatusCode.OK, (await PostRenderAsync(host, Tiers.First(t => t != tier))).StatusCode);

        HttpResponseMessage export = await host.Client.PostAsJsonAsync("/api/export/godot", new { unitId = UnitId });
        Assert.Equal(HttpStatusCode.BadRequest, export.StatusCode);
        Assert.Equal(error, await StudioRenders.ErrorOf(export));
    }

    /// <summary>
    /// Each animation frame fits a camera to its own pose, so pixels painted on the still would land off the figure. Painting
    /// the still leaves every frame as it was.
    /// </summary>
    [Fact]
    public async Task PaintingTheStillLeavesTheAnimationUnchanged()
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        await SaveOverridesAsync(host, tiers: []);
        IReadOnlyList<RgbaImage> before = await RenderAnimationAsync(host, "champion");
        RgbaImage still = await RenderAsync(host, "champion", "final");

        await SaveOverridesAsync(host, new Dictionary<string, object> { ["champion"] = StudioRenders.PaintedTier(still.Width, still.Height, PaintX, PaintY, PaintOf("champion")) });
        IReadOnlyList<RgbaImage> after = await RenderAnimationAsync(host, "champion");

        Assert.Equal(before.Count, after.Count);
        for (int i = 0; i < before.Count; i++)
        {
            Assert.True(before[i].Data.AsSpan().SequenceEqual(after[i].Data), $"Animation frame {i} changed when the still was painted.");
        }
    }

    /// <summary>
    /// The board preview is a render of its own, saved under its own key: a pixel painted on its canvas shows on it, and
    /// overrides painted on another canvas are refused, naming the board preview.
    /// </summary>
    [Fact]
    public async Task TheBoardPreviewTakesOnlyOverridesPaintedOnItsOwnCanvas()
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        RgbaImage board = await RenderAsync(host, BoardTier, "final");
        (int r, int g, int b) = PaintOf(BoardTier);

        await SaveOverridesAsync(host, new Dictionary<string, object> { [BoardKey] = StudioRenders.PaintedTier(board.Width, board.Height, BoardPaintX, BoardPaintY, (r, g, b)) });
        Assert.Equal((r, g, b, 0xff), StudioRenders.Pixel(await RenderAsync(host, BoardTier, "final"), BoardPaintX, BoardPaintY));

        int narrower = board.Width - 1;
        await SaveOverridesAsync(host, new Dictionary<string, object> { [BoardKey] = StudioRenders.PaintedTier(narrower, board.Height, BoardPaintX, BoardPaintY, (r, g, b)) });
        HttpResponseMessage refused = await PostRenderAsync(host, BoardTier);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        string error = await StudioRenders.ErrorOf(refused);
        Assert.Contains(UnitId, error);
        Assert.Contains("board preview", error, StringComparison.Ordinal);
        Assert.Contains($"{narrower}x{board.Height}", error);
        Assert.Contains($"{board.Width}x{board.Height}", error);
    }

    // A distinct colour per render, so a pixel that lands in another tier's token is caught.
    private static (int R, int G, int B) PaintOf(string tier) => tier switch
    {
        "standard" => (0x12, 0xab, 0x34),
        "elite" => (0x34, 0x12, 0xab),
        "champion" => (0xab, 0x34, 0x12),
        BoardTier => (0x2b, 0x8c, 0xd1),
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown tier."),
    };

    private static async Task SaveOverridesAsync(StudioTestHost host, Dictionary<string, object> tiers)
    {
        var doc = new
        {
            schemaVersion = 1,
            assetKind = "unitforge",
            unitId = UnitId,
            spec = string.Empty,
            proceduralTweaks = new { extraYawDeg = 25f, posePhase = 0.55f, lightMood = "Portrait", paletteOverrides = new { } },
            tiers,
        };
        HttpResponseMessage put = await host.Client.PutAsJsonAsync($"/api/overrides/{UnitId}", doc);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
    }

    private static async Task ExportAsync(StudioTestHost host)
    {
        HttpResponseMessage export = await host.Client.PostAsJsonAsync("/api/export/godot", new { unitId = UnitId });
        Assert.True(export.IsSuccessStatusCode, await export.Content.ReadAsStringAsync());
    }

    private static Task<HttpResponseMessage> PostRenderAsync(StudioTestHost host, string tier) =>
        host.Client.PostAsJsonAsync("/api/render", new { assetKind = "unitforge", unitId = UnitId, tier, includeBoard = false });

    private static async Task<RgbaImage> RenderAsync(StudioTestHost host, string tier, string channel) =>
        await StudioRenders.FrameOfAsync(host, await PostRenderAsync(host, tier), channel);

    private static async Task<IReadOnlyList<RgbaImage>> RenderAnimationAsync(StudioTestHost host, string tier)
    {
        HttpResponseMessage anim = await host.Client.PostAsJsonAsync("/api/render/anim", new { unitId = UnitId, tier, frames = 4 });
        Assert.Equal(HttpStatusCode.OK, anim.StatusCode);
        using JsonDocument doc = JsonDocument.Parse(await anim.Content.ReadAsStringAsync());
        List<RgbaImage> frames = [];
        foreach (JsonElement frameId in doc.RootElement.GetProperty("frameIds").EnumerateArray())
        {
            frames.Add(await StudioRenders.FetchPngAsync(host, frameId.GetString()!, "final"));
        }

        return frames;
    }

    private static RgbaImage Baked(StudioTestHost host, string tier) =>
        RawPngCodec.Decode(File.ReadAllBytes(Path.Combine(host.Paths.DefaultGodotUnitsDir, $"{UnitId}_{tier}.png")));

    private static RgbaImage BakedCutout(StudioTestHost host, string tier) =>
        RawPngCodec.Decode(File.ReadAllBytes(Path.Combine(host.Paths.DefaultGodotUnitsDir, $"{UnitId}_cutout_{tier}.png")));
}
