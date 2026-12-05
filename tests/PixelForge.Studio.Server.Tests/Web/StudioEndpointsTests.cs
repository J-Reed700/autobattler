using System.Net;
using System.Text;
using System.Text.Json;
using PixelForge.Studio.Server.Tests.Hosting;

namespace PixelForge.Studio.Server.Tests.Web;

/// <summary>HTTP integration tests for Studio endpoints, validation guards, metadata, and rendering.</summary>
public sealed class StudioEndpointsTests
{
    /// <summary>Verifies <c>/api/health</c> and <c>/api/metadata</c> return valid JSON payloads.</summary>
    [Fact]
    public async Task HealthAndMetadataReturnExpectedStructure()
    {
        await using StudioTestHost host = await StudioTestHost.StartAsync();

        HttpResponseMessage healthRes = await host.Client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, healthRes.StatusCode);
        using JsonDocument healthDoc = JsonDocument.Parse(await healthRes.Content.ReadAsStringAsync());
        Assert.True(healthDoc.RootElement.GetProperty("ok").GetBoolean());

        HttpResponseMessage metaRes = await host.Client.GetAsync("/api/metadata");
        Assert.Equal(HttpStatusCode.OK, metaRes.StatusCode);
        using JsonDocument metaDoc = JsonDocument.Parse(await metaRes.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Array, metaDoc.RootElement.GetProperty("toneKinds").ValueKind);
        Assert.Equal(JsonValueKind.Array, metaDoc.RootElement.GetProperty("materialSlots").ValueKind);
    }

    /// <summary>Verifies unsafe IDs, arbitrary manifestPath, and escaping outDir return HTTP 400.</summary>
    [Fact]
    public async Task SecurityGuardsRejectUnsafeIdsManifestPathAndOutDir()
    {
        await using StudioTestHost host = await StudioTestHost.StartAsync();

        HttpResponseMessage badId = await host.Client.GetAsync("/api/overrides/bad.id");
        Assert.Equal(HttpStatusCode.BadRequest, badId.StatusCode);

        HttpResponseMessage submitBad = await host.Client.PostAsJsonAsync(
            "/api/reviews/submit",
            new { batchId = "b1", manifestPath = "/etc/passwd" });
        Assert.Equal(HttpStatusCode.BadRequest, submitBad.StatusCode);

        HttpResponseMessage exportBad = await host.Client.PostAsJsonAsync(
            "/api/export/godot",
            new { unitId = "knight", outDir = "../../outside" });
        Assert.Equal(HttpStatusCode.BadRequest, exportBad.StatusCode);
    }

    /// <summary>Round-trips SDF override PUT and GET through HTTP endpoints.</summary>
    [Fact]
    public async Task OverridesPutAndGetRoundTripBackdropTiers()
    {
        await using StudioTestHost host = await StudioTestHost.StartAsync();

        var doc = new
        {
            schemaVersion = 1,
            assetKind = "backdrop",
            unitId = "void_arena",
            spec = "",
            tiers = new
            {
                near = new
                {
                    canvasSize = new[] { 64, 64 },
                    semanticLayers = Array.Empty<object>(),
                    rgbaLayers = Array.Empty<object>(),
                },
            },
        };

        HttpResponseMessage putRes = await host.Client.PutAsJsonAsync("/api/overrides/void_arena?assetKind=backdrop", doc);
        Assert.Equal(HttpStatusCode.OK, putRes.StatusCode);

        HttpResponseMessage getRes = await host.Client.GetAsync("/api/overrides/void_arena?assetKind=backdrop");
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);
        using JsonDocument body = JsonDocument.Parse(await getRes.Content.ReadAsStringAsync());
        Assert.True(body.RootElement.GetProperty("tiers").TryGetProperty("near", out _));
    }

    /// <summary>An override whose canvasSize is no canvas is refused when it is saved, so no render or bake ever reads it.</summary>
    [Fact]
    public async Task AnOverrideOnNoCanvasIsRefusedWhenSaved()
    {
        await using StudioTestHost host = await StudioTestHost.StartAsync();
        const string doc = """{"schemaVersion": 1, "assetKind": "backdrop", "unitId": "void_arena", "spec": "", "tiers": {"near": {"canvasSize": [0, 64], "semanticLayers": [], "rgbaLayers": []}}}""";

        using StringContent body = new(doc, Encoding.UTF8, "application/json");
        HttpResponseMessage putRes = await host.Client.PutAsync("/api/overrides/void_arena?assetKind=backdrop", body);
        Assert.Equal(HttpStatusCode.BadRequest, putRes.StatusCode);

        HttpResponseMessage getRes = await host.Client.GetAsync("/api/overrides/void_arena?assetKind=backdrop");
        Assert.Equal(HttpStatusCode.NoContent, getRes.StatusCode);
    }

    /// <summary>Verifies live UnitForge metadata, render, and PNG download bool query parsing when Harness.dll is built.</summary>
    [Fact]
    public async Task LiveHarnessRendersFrameAndExportsPngWithBoolDownloadParam()
    {
        await using StudioTestHost host = await StudioTestHost.StartAsync(useRealRepo: true);
        Assert.True(
            File.Exists(host.Paths.HarnessDllPath),
            $"Expected built Harness.dll at {host.Paths.HarnessDllPath}");

        HttpResponseMessage metaRes = await host.Client.GetAsync("/api/metadata");
        Assert.Equal(HttpStatusCode.OK, metaRes.StatusCode);
        using JsonDocument metaDoc = JsonDocument.Parse(await metaRes.Content.ReadAsStringAsync());
        Assert.NotEmpty(metaDoc.RootElement.GetProperty("toneKinds").EnumerateArray());
        Assert.NotEmpty(metaDoc.RootElement.GetProperty("materialSlots").EnumerateArray());

        HttpResponseMessage renderRes = await host.Client.PostAsJsonAsync(
            "/api/render",
            new { assetKind = "unitforge", unitId = "rift_hound", tier = "standard" });
        string renderBody = await renderRes.Content.ReadAsStringAsync();
        Assert.True(renderRes.IsSuccessStatusCode, $"{renderRes.StatusCode}: {renderBody}");
        using JsonDocument renderDoc = JsonDocument.Parse(renderBody);
        string frameId = renderDoc.RootElement.GetProperty("frameId").GetString()!;

        HttpResponseMessage pngInline = await host.Client.GetAsync($"/api/render/{frameId}/png?scale=1&channel=final&download=false");
        Assert.Equal(HttpStatusCode.OK, pngInline.StatusCode);
        Assert.Null(pngInline.Content.Headers.ContentDisposition);
        byte[] bytes = await pngInline.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 8 && bytes[0] == 0x89 && bytes[1] == 0x50);

        HttpResponseMessage pngDownload = await host.Client.GetAsync($"/api/render/{frameId}/png?scale=1&channel=final&download=true");
        Assert.Equal(HttpStatusCode.OK, pngDownload.StatusCode);
        Assert.NotNull(pngDownload.Content.Headers.ContentDisposition);
    }
}
