using System.Text.Json;
using Microsoft.AspNetCore.StaticFiles;
using PixelForge.Studio.Server.Reviews;

namespace PixelForge.Studio.Server.Web;

/// <summary>Maps review queue REST endpoints onto the PixelForge Studio web application.</summary>
public static class StudioReviewEndpoints
{
    /// <summary>Maps <c>/api/reviews/*</c> endpoints onto <paramref name="app"/>.</summary>
    public static void MapReviewRoutes(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.MapGet("/api/reviews", (ReviewQueueService queue) => Results.Ok(queue.ListBatches()));
        app.MapGet("/api/reviews/{batchId}", GetReviewBatch);
        app.MapGet("/api/reviews/{batchId}/files/{*relPath}", GetReviewBatchFile);
        app.MapPost("/api/reviews/submit", HandleSubmitAsync);
        app.MapPut("/api/reviews/{batchId}/units/{unitId}", SaveUnitReviewAsync);
        app.MapPost("/api/reviews/{batchId}/export", ExportReviewBatchAsync);
    }

    private static IResult GetReviewBatch(string batchId, ReviewQueueService queue)
    {
        try
        {
            ReviewManifest? batch = queue.GetBatch(batchId);
            return batch is null ? Results.NotFound() : Results.Ok(batch);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static IResult GetReviewBatchFile(string batchId, string relPath, ReviewQueueService queue)
    {
        try
        {
            string? fullPath = queue.ResolveBatchFile(batchId, relPath);
            if (fullPath is null)
            {
                return Results.NotFound();
            }

            FileExtensionContentTypeProvider provider = new();
            string contentType = provider.TryGetContentType(fullPath, out string? mime) ? mime : "application/octet-stream";
            return Results.File(fullPath, contentType);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> SaveUnitReviewAsync(
        string batchId,
        string unitId,
        UnitReviewState state,
        ReviewQueueService queue,
        StudioWebSocketHub ws)
    {
        try
        {
            UnitReviewState? saved = queue.SaveUnitReview(batchId, unitId, state);
            if (saved is null)
            {
                return Results.NotFound();
            }

            await ws.BroadcastAsync("review_updated", new { batchId, unitId, decision = saved.Decision })
                .ConfigureAwait(false);
            return Results.Ok(saved);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    private static async Task<IResult> ExportReviewBatchAsync(
        string batchId,
        FeedbackExporter exporter,
        StudioWebSocketHub ws)
    {
        try
        {
            ExportResultDto result = exporter.ExportBatch(batchId);
            await ws.BroadcastAsync("batch_exported", new { batchId, bundlePath = result.BundlePath })
                .ConfigureAwait(false);
            return Results.Ok(result);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return Results.NotFound(new { error = ex.Message });
        }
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

        try
        {
            SubmitManifestRequest? wrapper = JsonSerializer.Deserialize<SubmitManifestRequest>(body, StudioJson.CamelCase);
            if (!string.IsNullOrWhiteSpace(wrapper?.ManifestPath))
            {
                return Results.BadRequest(new { error = "manifestPath is not permitted over HTTP." });
            }

            ReviewManifest? manifest = wrapper?.Manifest ?? JsonSerializer.Deserialize<ReviewManifest>(body, StudioJson.CamelCase);
            if (manifest is null)
            {
                return Results.BadRequest(new { error = "Invalid review_manifest JSON." });
            }

            ReviewManifest registered = queue.RegisterManifest(manifest);
            await ws.BroadcastAsync("batch_submitted", new
            {
                batchId = registered.BatchId,
                title = registered.Title,
                unitCount = registered.Items.Count,
            }).ConfigureAwait(false);

            return Results.Ok(new { batchId = registered.BatchId, url = $"/api/reviews/{registered.BatchId}" });
        }
        catch (Exception ex) when (ex is ArgumentException or JsonException or InvalidDataException)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }
}
