using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Export;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Reviews;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server;

/// <summary>CLI and ASP.NET Core Kestrel host entry point for PixelForge Studio Server.</summary>
public static class Program
{
    private const int DefaultPort = 4173;

    /// <summary>Dispatches <c>serve</c> or <c>submit</c> subcommands.</summary>
    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        if (args.Length == 0 || string.Equals(args[0], "serve", StringComparison.OrdinalIgnoreCase))
        {
            int port = ParsePort(args, DefaultPort);
            await RunServerAsync(port).ConfigureAwait(false);
            return 0;
        }

        if (string.Equals(args[0], "submit", StringComparison.OrdinalIgnoreCase))
        {
            return await RunSubmitAsync(args).ConfigureAwait(false);
        }

        if (string.Equals(args[0], "export-sprites", StringComparison.OrdinalIgnoreCase))
        {
            return await RunExportSpritesAsync(args).ConfigureAwait(false);
        }

        if (string.Equals(args[0], "export-godot", StringComparison.OrdinalIgnoreCase))
        {
            return await RunExportGodotAsync(args).ConfigureAwait(false);
        }

        Console.Error.WriteLine("Usage: serve [--port 4173] | submit --manifest <path> [--port 4173] | export-sprites [--unit <id>] [--only-overridden] [--out <dir>] | export-godot [--unit <id>] [--only-overridden] [--out <dir>]");
        return 2;
    }

    private static async Task RunServerAsync(int port)
    {
        StudioPaths paths = new(StudioPaths.FindRepoRoot());
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
        ConfigureServices(builder, paths, port);

        WebApplication app = builder.Build();
        app.UseCors("StudioDev");
        app.UseWebSockets();
        app.MapStudioEndpoints(paths);

        HarnessAssemblyHost harness = app.Services.GetRequiredService<HarnessAssemblyHost>();
        harness.TryPreload();

        Console.WriteLine($"PixelForge Studio Server listening on http://127.0.0.1:{port}");
        await app.RunAsync().ConfigureAwait(false);
    }

    private static void ConfigureServices(WebApplicationBuilder builder, StudioPaths paths, int port)
    {
        builder.Services.Configure<JsonOptions>(opts =>
            opts.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

        builder.Services.AddCors(opts => opts.AddPolicy("StudioDev", policy =>
            policy.WithOrigins(
                    $"http://127.0.0.1:{port}",
                    $"http://localhost:{port}",
                    "http://localhost:5173",
                    "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

        builder.Services.AddSingleton(paths);
        builder.Services.AddSingleton<StudioWebSocketHub>();
        builder.Services.AddSingleton<OverrideStore>();
        builder.Services.AddSingleton<OverrideApplier>();
        builder.Services.AddSingleton<OverrideMigrator>();
        builder.Services.AddSingleton<DiagnosticEncoder>();
        builder.Services.AddSingleton<LintAnalyzer>();
        builder.Services.AddSingleton<ProceduralTweaksApplier>();
        builder.Services.AddSingleton<HarnessAssemblyHost>();
        builder.Services.AddSingleton<SdfAssetCatalog>();
        builder.Services.AddSingleton<PartsCatalogService>();
        builder.Services.AddSingleton<AssetCatalogService>();
        builder.Services.AddSingleton<UnitForgeApiExecutor>();
        builder.Services.AddSingleton<HarnessPipelineExecutor>();
        builder.Services.AddSingleton<SdfAssetRenderService>();
        builder.Services.AddSingleton<StudioRenderService>();
        builder.Services.AddSingleton<SpriteExportService>();
        builder.Services.AddSingleton<GodotAssetExportService>();
        builder.Services.AddSingleton<ReviewQueueService>();
        builder.Services.AddSingleton<FeedbackExporter>();
        builder.Services.AddHostedService<HarnessFileWatcher>();
    }

    private static async Task<int> RunSubmitAsync(string[] args)
    {
        string? manifestPath = ParseFlagValue(args, "--manifest");
        if (string.IsNullOrWhiteSpace(manifestPath))
        {
            Console.Error.WriteLine("Usage: submit --manifest <path> [--port 4173]");
            return 2;
        }

        StudioPaths paths = new(StudioPaths.FindRepoRoot());
        OverrideStore overrideStore = new(paths);
        ReviewQueueService queue = new(paths, overrideStore);
        ReviewManifest registered = queue.RegisterFromManifestFile(manifestPath);
        Console.WriteLine($"Registered review batch '{registered.BatchId}' ({registered.Items.Count} units) in {paths.ReviewsInboxDir}.");

        int port = ParsePort(args, DefaultPort);
        await NotifyRunningServerAsync(port, registered).ConfigureAwait(false);
        return 0;
    }

    private static async Task<int> RunExportSpritesAsync(string[] args)
    {
        StudioPaths paths = new(StudioPaths.FindRepoRoot());
        OverrideStore overrideStore = new(paths);
        OverrideApplier overrideApplier = new();
        DiagnosticEncoder encoder = new();
        LintAnalyzer lintAnalyzer = new();
        ProceduralTweaksApplier tweaksApplier = new();
        using HarnessAssemblyHost harness = new(paths);
        harness.TryPreload();
        SdfAssetCatalog sdfCatalog = new(harness, overrideStore);
        AssetCatalogService catalog = new(paths, sdfCatalog);
        UnitForgeApiExecutor apiExecutor = new(encoder, lintAnalyzer);
        HarnessPipelineExecutor pipelineExecutor = new(overrideApplier, encoder, tweaksApplier, lintAnalyzer);
        SpriteExportService exporter = new(paths, catalog, overrideStore, harness, apiExecutor, pipelineExecutor);

        SpriteExportRequest req = new()
        {
            UnitId = ParseFlagValue(args, "--unit"),
            OnlyOverridden = args.Any(a => string.Equals(a, "--only-overridden", StringComparison.OrdinalIgnoreCase)),
            OutDir = ParseFlagValue(args, "--out"),
        };
        SpriteExportResponse res = await exporter.ExportAsync(req).ConfigureAwait(false);
        Console.WriteLine($"Exported {res.ExportedUnits} unit(s) ({res.Files.Count} PNGs) -> {res.ManifestPath}");
        return 0;
    }

    private static async Task<int> RunExportGodotAsync(string[] args)
    {
        StudioPaths paths = new(StudioPaths.FindRepoRoot());
        OverrideStore overrideStore = new(paths);
        DiagnosticEncoder encoder = new();
        using HarnessAssemblyHost harness = new(paths);
        harness.TryPreload();
        SdfAssetCatalog sdfCatalog = new(harness, overrideStore);
        AssetCatalogService catalog = new(paths, sdfCatalog);
        GodotAssetExportService exporter = new(paths, catalog, overrideStore, harness, encoder);

        GodotExportRequest req = new()
        {
            UnitId = ParseFlagValue(args, "--unit"),
            OnlyOverridden = args.Any(a => string.Equals(a, "--only-overridden", StringComparison.OrdinalIgnoreCase)),
            OutDir = ParseFlagValue(args, "--out"),
        };
        GodotExportResponse res = await exporter.ExportAsync(req).ConfigureAwait(false);
        Console.WriteLine($"Exported {res.ExportedUnits} Godot unit(s) ({res.Files.Count} PNGs) -> {res.ManifestPath}");
        return 0;
    }

    private static async Task NotifyRunningServerAsync(int port, ReviewManifest manifest)
    {
        try
        {
            using HttpClient client = new() { Timeout = TimeSpan.FromSeconds(2) };
            using HttpResponseMessage res = await client
                .PostAsJsonAsync($"http://127.0.0.1:{port}/api/reviews/submit", new { manifest })
                .ConfigureAwait(false);
            if (res.IsSuccessStatusCode)
            {
                Console.WriteLine($"Notified running Studio server on port {port}.");
            }
        }
        catch (HttpRequestException)
        {
        }
        catch (TaskCanceledException)
        {
        }
    }

    private static int ParsePort(string[] args, int fallback)
    {
        string? raw = ParseFlagValue(args, "--port");
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int port) && port > 0
            ? port
            : fallback;
    }

    private static string? ParseFlagValue(string[] args, string flag)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }

        return null;
    }
}
