using System.Globalization;
using System.Net.WebSockets;
using Microsoft.Extensions.FileProviders;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;

namespace PixelForge.Studio.Server.Web;

/// <summary>Maps PixelForge Studio REST endpoints, <c>/ws/studio</c>, and compiled static SPA assets.</summary>
public static class StudioEndpointMapper
{
    /// <summary>Maps all Studio HTTP and WebSocket endpoints onto <paramref name="app"/>.</summary>
    public static void MapStudioEndpoints(this WebApplication app, StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(paths);

        MapAssetAndRenderRoutes(app);
        MapOverrideAndHarnessRoutes(app);
        MapExportRoutes(app);
        app.MapReviewRoutes();
        MapWebSocketAndStaticSpa(app, paths);
    }

    private static void MapAssetAndRenderRoutes(WebApplication app)
    {
        app.MapGet("/api/health", GetHealthAsync);
        app.MapGet("/api/metadata", GetMetadata);
        app.MapGet("/api/assets", async (AssetCatalogService catalog, CancellationToken ct) =>
            Results.Ok(await catalog.ListAssetsAsync(ct).ConfigureAwait(false)));
        app.MapGet("/api/parts", async (PartsCatalogService parts, CancellationToken ct) =>
            Results.Ok(await parts.ListPartsAsync(ct).ConfigureAwait(false)));
        app.MapPost("/api/render", RenderFrameAsync);
        app.MapPost("/api/render/anim", RenderAnimAsync);
        app.MapGet("/api/render/{frameId}/png", ExportRenderPng);
        app.MapGet("/api/render/{frameId}/{channel}", GetRenderChannel);
    }

    private static async Task<IResult> GetHealthAsync(
        HarnessAssemblyHost harness,
        AssetCatalogService catalog,
        CancellationToken ct)
    {
        IReadOnlyList<AssetSummary> assets = await catalog.ListAssetsAsync(ct).ConfigureAwait(false);
        (IReadOnlyList<string> toneKinds, IReadOnlyList<string> materialSlots) = harness.GetEnumMetadata();
        return Results.Ok(new
        {
            ok = true,
            harnessLoaded = harness.IsLoaded,
            hasUnitForgeApi = harness.HasUnitForgeApi,
            unitCount = assets.Count,
            toneKinds,
            materialSlots,
        });
    }

    private static IResult GetMetadata(HarnessAssemblyHost harness)
    {
        (IReadOnlyList<string> toneKinds, IReadOnlyList<string> materialSlots) = harness.GetEnumMetadata();
        return Results.Ok(new { toneKinds, materialSlots });
    }

    private static async Task<IResult> RenderFrameAsync(RenderRequest req, StudioRenderService render, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.UnitId) && string.IsNullOrWhiteSpace(req.Spec))
        {
            return Results.BadRequest(new { error = "unitId or spec is required." });
        }

        try
        {
            return Results.Ok(await render.RenderAsync(req, ct).ConfigureAwait(false));
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> RenderAnimAsync(AnimRenderRequest req, StudioRenderService render, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.UnitId) && string.IsNullOrWhiteSpace(req.Spec))
        {
            return Results.BadRequest(new { error = "unitId or spec is required." });
        }

        try
        {
            return Results.Ok(await render.RenderAnimAsync(req, ct).ConfigureAwait(false));
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static IResult GetRenderChannel(string frameId, string channel, StudioRenderService render, HttpResponse res)
    {
        if (!render.TryGetChannel(frameId, channel, out CachedRenderFrame frame, out byte[] bytes))
        {
            return Results.NotFound();
        }

        res.Headers["X-Image-Width"] = frame.Width.ToString(CultureInfo.InvariantCulture);
        res.Headers["X-Image-Height"] = frame.Height.ToString(CultureInfo.InvariantCulture);
        return Results.Bytes(bytes, "application/octet-stream");
    }

    private static IResult ExportRenderPng(
        string frameId,
        int? scale,
        string? channel,
        bool? download,
        StudioRenderService render)
    {
        string ch = string.IsNullOrWhiteSpace(channel) ? "final" : channel;
        if (!render.TryGetChannel(frameId, ch, out CachedRenderFrame frame, out byte[] bytes))
        {
            return Results.NotFound();
        }

        int clampedScale = Math.Clamp(scale ?? 1, 1, 8);
        RgbaImage img = new(frame.Width, frame.Height, bytes);
        if (clampedScale > 1)
        {
            img = img.ScaleNearest(clampedScale);
        }

        byte[] png = RawPngCodec.Encode(img);
        return download == true
            ? Results.File(png, "image/png", $"{frameId}_{ch}_{clampedScale}x.png")
            : Results.Bytes(png, "image/png");
    }

    private static void MapOverrideAndHarnessRoutes(WebApplication app)
    {
        app.MapGet("/api/overrides/{unitId}", GetOverride);
        app.MapPut("/api/overrides/{unitId}", SaveOverrideAsync);
        app.MapPost("/api/overrides/{unitId}/align", AlignOverridesAsync);
        app.MapPost("/api/harness/rebuild", RebuildHarnessAsync);
    }

    private static IResult GetOverride(string unitId, string? assetKind, OverrideStore store)
    {
        try
        {
            OverrideDocument? doc = store.Load(unitId, assetKind ?? "unitforge");
            return doc is null ? Results.NoContent() : Results.Ok(doc);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> SaveOverrideAsync(
        string unitId,
        string? assetKind,
        OverrideDocument doc,
        OverrideStore store,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        try
        {
            string kind = assetKind ?? doc.AssetKind;
            OverrideDocument saved = store.Save(unitId, doc, kind);
            await ws.BroadcastAsync("override_saved", new { unitId = saved.UnitId, assetKind = saved.AssetKind }, ct)
                .ConfigureAwait(false);
            return Results.Ok(saved);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> AlignOverridesAsync(
        string unitId,
        string? assetKind,
        AlignOverridesRequest req,
        OverrideMigrator migrator,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        try
        {
            OverrideDocument? aligned = migrator.AlignTier(unitId, req, assetKind ?? "unitforge");
            if (aligned is null)
            {
                return Results.NotFound();
            }

            await ws.BroadcastAsync("override_saved", new { unitId = aligned.UnitId, assetKind = aligned.AssetKind }, ct)
                .ConfigureAwait(false);
            return Results.Ok(aligned);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> RebuildHarnessAsync(
        HarnessAssemblyHost harness,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        RebuildResultDto result = await harness.RebuildAsync(ct).ConfigureAwait(false);
        await ws.BroadcastAsync("harness_reloaded", new { ok = result.Ok, elapsedMs = result.ElapsedMs }, ct)
            .ConfigureAwait(false);
        return Results.Ok(result);
    }

    private static void MapExportRoutes(WebApplication app)
    {
        app.MapPost("/api/export/sprites", ExportSpritesAsync);
        app.MapPost("/api/export/godot", ExportGodotAsync);
    }

    private static async Task<IResult> ExportSpritesAsync(
        SpriteExportRequest req,
        SpriteExportService exporter,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        try
        {
            SpriteExportResponse result = await exporter.ExportAsync(req, ct).ConfigureAwait(false);
            await ws.BroadcastAsync("sprites_exported", new { result.ExportedUnits, result.ManifestPath }, ct)
                .ConfigureAwait(false);
            return Results.Ok(result);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> ExportGodotAsync(
        GodotExportRequest req,
        GodotAssetExportService exporter,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        try
        {
            GodotExportResponse result = await exporter.ExportAsync(req, ct).ConfigureAwait(false);
            await ws.BroadcastAsync("godot_exported", new { result.ExportedUnits, result.ManifestPath }, ct)
                .ConfigureAwait(false);
            return Results.Ok(result);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static void MapWebSocketAndStaticSpa(WebApplication app, StudioPaths paths)
    {
        app.Map("/ws/studio", HandleWebSocketAsync);
        if (!Directory.Exists(paths.WebDistDir))
        {
            return;
        }

        PhysicalFileProvider provider = new(paths.WebDistDir);
        app.Lifetime.ApplicationStopping.Register(provider.Dispose);
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = provider });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = provider });
        app.MapFallback(ctx => ServeSpaFallbackAsync(ctx, paths.WebDistDir));
    }

    private static async Task HandleWebSocketAsync(
        HttpContext ctx,
        StudioWebSocketHub hub,
        HarnessAssemblyHost harness,
        AssetCatalogService catalog)
    {
        if (!ctx.WebSockets.IsWebSocketRequest)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using WebSocket socket = await ctx.WebSockets.AcceptWebSocketAsync().ConfigureAwait(false);
        IReadOnlyList<AssetSummary> assets = await catalog.ListAssetsAsync(ctx.RequestAborted).ConfigureAwait(false);
        var payload = new { harnessLoaded = harness.IsLoaded, unitCount = assets.Count };
        await hub.HandleConnectionAsync(socket, payload, ctx.RequestAborted).ConfigureAwait(false);
    }

    private static async Task ServeSpaFallbackAsync(HttpContext ctx, string webDistDir)
    {
        string index = Path.Combine(webDistDir, "index.html");
        if (File.Exists(index) && !ctx.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.SendFileAsync(index).ConfigureAwait(false);
            return;
        }

        ctx.Response.StatusCode = StatusCodes.Status404NotFound;
    }
}
