using System.Net;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.Tests.Hosting;

namespace PixelForge.Studio.Server.Tests.Rendering;

/// <summary>An SDF asset's overrides apply only to a render of the canvas they were painted on, as a unit's do.</summary>
public sealed class SdfOverrideRenderTests
{
    private const string Emblem = "map_icon_shrine";
    private const string Tier = "default";
    private const string UnitsTxt = "u:rift_hound:Idle:0.2:-28\n";
    private const int PaintX = 20;
    private const int PaintY = 24;
    private static readonly (int R, int G, int B) Paint = (0x12, 0xab, 0x34);

    /// <summary>
    /// A draft painted on the emblem's own canvas shows its pixel. One painted on a canvas that differs in either dimension
    /// is refused with a 400 naming the emblem, its tier and both sizes, rather than painted shifted.
    /// </summary>
    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    public async Task EmblemOverridesApplyOnlyToTheCanvasTheyWerePaintedOn(int narrower, int shorter)
    {
        await using StudioTestHost host = await StudioTestHost.StartWithHarnessAsync(UnitsTxt);
        RgbaImage plain = await StudioRenders.FrameOfAsync(host, await PostRenderAsync(host, draft: null), "final");

        RgbaImage painted = await StudioRenders.FrameOfAsync(host, await PostRenderAsync(host, Draft(plain.Width, plain.Height)), "final");
        Assert.Equal((Paint.R, Paint.G, Paint.B, 0xff), StudioRenders.Pixel(painted, PaintX, PaintY));

        (int width, int height) = (plain.Width - narrower, plain.Height - shorter);
        HttpResponseMessage refused = await PostRenderAsync(host, Draft(width, height));
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        string error = await StudioRenders.ErrorOf(refused);
        Assert.Contains($"{Emblem}'s {Tier} tier", error, StringComparison.Ordinal);
        Assert.Contains($"{width}x{height}", error, StringComparison.Ordinal);
        Assert.EndsWith($"the render is {plain.Width}x{plain.Height}.", error, StringComparison.Ordinal);
    }

    private static object Draft(int width, int height) => new
    {
        schemaVersion = 1,
        assetKind = "emblem",
        unitId = Emblem,
        spec = string.Empty,
        tiers = new Dictionary<string, object> { [Tier] = StudioRenders.PaintedTier(width, height, PaintX, PaintY, Paint) },
    };

    private static Task<HttpResponseMessage> PostRenderAsync(StudioTestHost host, object? draft) =>
        host.Client.PostAsJsonAsync("/api/render", new { assetKind = "emblem", unitId = Emblem, tier = Tier, overrideDraft = draft });
}
