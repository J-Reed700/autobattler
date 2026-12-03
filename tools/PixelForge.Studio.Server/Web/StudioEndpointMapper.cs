using System.Net.WebSockets;
using System.Text.Json;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Reviews;

namespace PixelForge.Studio.Server.Web;

/// <summary>Maps PixelForge Studio REST endpoints, <c>/ws/studio</c>, and compiled static SPA assets.</summary>
public static class StudioEndpointMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>Maps all Studio HTTP and WebSocket endpoints onto <paramref name="app"/>.</summary>
    public static void MapStudioEndpoints(this WebApplication app, StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(paths);

        MapAssetAndRenderRoutes(app);
        MapOverrideAndHarnessRoutes(app);
        MapExportRoutes(app);
        MapReviewReadRoutes(app);
        MapReviewMutationRoutes(app);
        MapWebSocketAndStaticSpa(app, paths);
    }

    private static void MapAssetAndRenderRoutes(WebApplication app)
    {
        app.MapGet("/api/health", (HarnessAssemblyHost harness, AssetCatalogService catalog) =>
            Results.Ok(new
            {
                ok = true,
                harnessLoaded = harness.IsLoaded,
                hasUnitForgeApi = harness.HasUnitForgeApi,
                unitCount = catalog.ListAssets().Count,
            }));

        app.MapGet("/api/assets", (AssetCatalogService catalog) => Results.Ok(catalog.ListAssets()));

        app.MapGet("/api/parts", (PartsCatalogService parts) => Results.Ok(parts.ListParts()));

        app.MapPost("/api/render", RenderFrameAsync);

        app.MapPost("/api/render/anim", RenderAnimAsync);

        app.MapGet("/api/render/{frameId}/png", (
            string frameId,
            int? scale,
            string? channel,
            bool? download,
            StudioRenderService render) => ExportRenderPng(frameId, scale, channel, download, render));

        app.MapGet("/api/render/{frameId}/{channel}", (string frameId, string channel, StudioRenderService render, HttpResponse res) =>
            GetRenderChannel(frameId, channel, render, res));
    }

    private static async Task<IResult> RenderFrameAsync(RenderRequest req, StudioRenderService render, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.UnitId) && string.IsNullOrWhiteSpace(req.Spec))
        {
            return Results.BadRequest(new { error = "unitId or spec is required." });
        }

        return Results.Ok(await render.RenderAsync(req, ct).ConfigureAwait(false));
    }

    private static async Task<IResult> RenderAnimAsync(AnimRenderRequest req, StudioRenderService render, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.UnitId) && string.IsNullOrWhiteSpace(req.Spec))
        {
            return Results.BadRequest(new { error = "unitId or spec is required." });
        }

        return Results.Ok(await render.RenderAnimAsync(req, ct).ConfigureAwait(false));
    }

    private static IResult GetRenderChannel(string frameId, string channel, StudioRenderService render, HttpResponse res)
    {
        if (!render.TryGetChannel(frameId, channel, out CachedRenderFrame frame, out byte[] bytes))
        {
            return Results.NotFound();
        }

        res.Headers["X-Image-Width"] = frame.Width.ToString(System.Globalization.CultureInfo.InvariantCulture);
        res.Headers["X-Image-Height"] = frame.Height.ToString(System.Globalization.CultureInfo.InvariantCulture);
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
        app.MapGet("/api/overrides/{unitId}", (string unitId, string? assetKind, OverrideStore store) =>
        {
            OverrideDocument? doc = store.Load(unitId, assetKind ?? "unitforge");
            return doc is null ? Results.NoContent() : Results.Ok(doc);
        });

        app.MapPut("/api/overrides/{unitId}", async (
            string unitId,
            string? assetKind,
            OverrideDocument doc,
            OverrideStore store,
            StudioWebSocketHub ws,
            CancellationToken ct) =>
        {
            string kind = assetKind ?? doc.AssetKind;
            OverrideDocument saved = store.Save(unitId, doc, kind);
            await ws.BroadcastAsync("override_saved", new { unitId, assetKind = saved.AssetKind }, ct).ConfigureAwait(false);
            return Results.Ok(saved);
        });

        app.MapPost("/api/overrides/{unitId}/align", async (
            string unitId,
            string? assetKind,
            AlignOverridesRequest req,
            OverrideMigrator migrator,
            StudioWebSocketHub ws,
            CancellationToken ct) => await AlignOverridesAsync(unitId, assetKind ?? "unitforge", req, migrator, ws, ct).ConfigureAwait(false));

        app.MapPost("/api/harness/rebuild", async (HarnessAssemblyHost harness, StudioWebSocketHub ws, CancellationToken ct) =>
        {
            RebuildResultDto result = await harness.RebuildAsync(ct).ConfigureAwait(false);
            await ws.BroadcastAsync("harness_reloaded", new { ok = result.Ok, elapsedMs = result.ElapsedMs }, ct).ConfigureAwait(false);
            return Results.Ok(result);
        });
    }

    private static void MapExportRoutes(WebApplication app)
    {
        app.MapPost("/api/export/sprites", async (
            SpriteExportRequest req,
            SpriteExportService exporter,
            StudioWebSocketHub ws,
            CancellationToken ct) =>
        {
            SpriteExportResponse result = await exporter.ExportAsync(req, ct).ConfigureAwait(false);
            await ws.BroadcastAsync("sprites_exported", new { result.ExportedUnits, result.ManifestPath }, ct).ConfigureAwait(false);
            return Results.Ok(result);
        });

        app.MapPost("/api/export/godot", async (
            GodotExportRequest req,
            GodotAssetExportService exporter,
            StudioWebSocketHub ws,
            CancellationToken ct) =>
        {
            GodotExportResponse result = await exporter.ExportAsync(req, ct).ConfigureAwait(false);
            await ws.BroadcastAsync("godot_exported", new { result.ExportedUnits, result.ManifestPath }, ct).ConfigureAwait(false);
            return Results.Ok(result);
        });
    }

    private static async Task<IResult> AlignOverridesAsync(
        string unitId,
        string assetKind,
        AlignOverridesRequest req,
        OverrideMigrator migrator,
        StudioWebSocketHub ws,
        CancellationToken ct)
    {
        OverrideDocument? aligned = migrator.AlignTier(unitId, req, assetKind);
        if (aligned is null)
        {
            return Results.NotFound();
        }

        await ws.BroadcastAsync("override_saved", new { unitId, assetKind = aligned.AssetKind }, ct).ConfigureAwait(false);
        return Results.Ok(aligned);
    }

    private static void MapReviewReadRoutes(WebApplication app)
    {
        app.MapGet("/api/reviews", (ReviewQueueService queue) => Results.Ok(queue.ListBatches()));

        app.MapGet("/api/reviews/{batchId}", (string batchId, ReviewQueueService queue) =>
        {
            ReviewManifest? batch = queue.GetBatch(batchId);
            return batch is null ? Results.NotFound() : Results.Ok(batch);
        });

        app.MapGet("/api/reviews/{batchId}/files/{*relPath}", (string batchId, string relPath, ReviewQueueService queue) =>
        {
            string? fullPath = queue.ResolveBatchFile(batchId, relPath);
            if (fullPath is null)
            {
                return Results.NotFound();
            }

            FileExtensionContentTypeProvider provider = new();
            string contentType = provider.TryGetContentType(fullPath, out string? mime) ? mime : "application/octet-stream";
            return Results.File(fullPath, contentType);
        });
    }

    private static void MapReviewMutationRoutes(WebApplication app)
    {
        app.MapPost("/api/reviews/submit", async (HttpRequest httpReq, ReviewQueueService queue, StudioWebSocketHub ws) =>
            await HandleSubmitAsync(httpReq, queue, ws).ConfigureAwait(false));

        app.MapPut("/api/reviews/{batchId}/units/{unitId}", async (
            string batchId,
            string unitId,
            UnitReviewState state,
            ReviewQueueService queue,
            StudioWebSocketHub ws) =>
        {
            UnitReviewState? saved = queue.SaveUnitReview(batchId, unitId, state);
            if (saved is null)
            {
                return Results.NotFound();
            }

            await ws.BroadcastAsync("review_updated", new { batchId, unitId, decision = saved.Decision }).ConfigureAwait(false);
            return Results.Ok(saved);
        });

        app.MapPost("/api/reviews/{batchId}/export", async (string batchId, FeedbackExporter exporter, StudioWebSocketHub ws) =>
        {
            ExportResultDto result = exporter.ExportBatch(batchId);
            await ws.BroadcastAsync("batch_exported", new { batchId, bundlePath = result.BundlePath }).ConfigureAwait(false);
            return Results.Ok(result);
        });
    }

    private static async Task<IResult> HandleSubmitAsync(
        HttpRequest httpReq,
        ReviewQueueService queue,
        StudioWebSocketHub ws)
    {
        using StreamReader reader = new(httpReq.Body);
        string body = await reader.ReadToEndAsync().ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body))
        {
            return Results.BadRequest(new { error = "Empty request body." });
        }

        SubmitManifestRequest? wrapper = JsonSerializer.Deserialize<SubmitManifestRequest>(body, JsonOptions);
        ReviewManifest registered;
        if (!string.IsNullOrWhiteSpace(wrapper?.ManifestPath))
        {
            registered = queue.RegisterFromManifestFile(wrapper.ManifestPath);
        }
        else if (wrapper?.Manifest is not null)
        {
            registered = queue.RegisterManifest(wrapper.Manifest);
        }
        else
        {
            ReviewManifest direct = JsonSerializer.Deserialize<ReviewManifest>(body, JsonOptions)
                ?? throw new InvalidDataException("Invalid review_manifest JSON.");
            registered = queue.RegisterManifest(direct);
        }

        await ws.BroadcastAsync("batch_submitted", new
        {
            batchId = registered.BatchId,
            title = registered.Title,
            unitCount = registered.Items.Count,
        }).ConfigureAwait(false);

        return Results.Ok(new { batchId = registered.BatchId, url = $"/api/reviews/{registered.BatchId}" });
    }

    private static void MapWebSocketAndStaticSpa(WebApplication app, StudioPaths paths)
    {
        app.Map("/ws/studio", async (
            HttpContext ctx,
            StudioWebSocketHub hub,
            HarnessAssemblyHost harness,
            AssetCatalogService catalog) =>
        {
            if (!ctx.WebSockets.IsWebSocketRequest)
            {
                ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            using WebSocket socket = await ctx.WebSockets.AcceptWebSocketAsync().ConfigureAwait(false);
            var payload = new { harnessLoaded = harness.IsLoaded, unitCount = catalog.ListAssets().Count };
            await hub.HandleConnectionAsync(socket, payload, ctx.RequestAborted).ConfigureAwait(false);
        });

        if (Directory.Exists(paths.WebDistDir))
        {
            PhysicalFileProvider provider = new(paths.WebDistDir);
            app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = provider });
            app.UseStaticFiles(new StaticFileOptions { FileProvider = provider });
            app.MapFallback(async ctx =>
            {
                string index = Path.Combine(paths.WebDistDir, "index.html");
                if (File.Exists(index) && !ctx.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
                {
                    ctx.Response.ContentType = "text/html; charset=utf-8";
                    await ctx.Response.SendFileAsync(index).ConfigureAwait(false);
                    return;
                }

                ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            });
        }
    }
}
