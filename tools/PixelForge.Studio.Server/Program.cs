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

        Console.Error.WriteLine("Usage: serve [--port 4173] | submit --manifest <path> [--port 4173] | export-sprites [--unit <id>] [--only-overridden] [--out <dir>] | export-godot [--unit <id>] [--only-overridden] [--force] [--out <dir>]");
        return 2;
    }

    /// <summary>Registers PixelForge Studio services onto <paramref name="services"/>.</summary>
    public static void ConfigureStudioServices(IServiceCollection services, StudioPaths paths, int port = DefaultPort)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(paths);

        services.Configure<JsonOptions>(opts =>
            opts.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

        services.AddCors(opts => opts.AddPolicy("StudioDev", policy =>
            policy.WithOrigins(
                    $"http://127.0.0.1:{port}",
                    $"http://localhost:{port}",
                    "http://localhost:5173",
                    "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

        services.AddSingleton(paths);
        services.AddSingleton<StudioWebSocketHub>();
        services.AddSingleton<OverrideStore>();
        services.AddSingleton<OverrideApplier>();
        services.AddSingleton<OverrideMigrator>();
        services.AddSingleton<DiagnosticEncoder>();
        services.AddSingleton<LintAnalyzer>();
        services.AddSingleton<HarnessAssemblyHost>();
        services.AddSingleton<SdfAssetCatalog>();
        services.AddSingleton<PartsCatalogService>();
        services.AddSingleton<AssetCatalogService>();
        services.AddSingleton<UnitForgeApiExecutor>();
        services.AddSingleton<SdfAssetRenderService>();
        services.AddSingleton<StudioRenderService>();
        services.AddSingleton<UnitExportRunner>();
        services.AddSingleton<SpriteExportService>();
        services.AddSingleton<GodotAssetExportService>();
        services.AddSingleton<ReviewQueueService>();
        services.AddSingleton<FeedbackExporter>();
        services.AddHostedService<HarnessFileWatcher>();
    }

    private static async Task RunServerAsync(int port)
    {
        StudioPaths paths = new(StudioPaths.FindRepoRoot());
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
        ConfigureStudioServices(builder.Services, paths, port);

        WebApplication app = builder.Build();
        app.UseCors("StudioDev");
        app.UseWebSockets();
        app.MapStudioEndpoints(paths);

        HarnessAssemblyHost harness = app.Services.GetRequiredService<HarnessAssemblyHost>();
        harness.TryPreload();

        Console.WriteLine($"PixelForge Studio Server listening on http://127.0.0.1:{port}");
        await app.RunAsync().ConfigureAwait(false);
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
        DiagnosticEncoder encoder = new();
        LintAnalyzer lintAnalyzer = new();
        using HarnessAssemblyHost harness = new(paths);
        harness.TryPreload();
        using SdfAssetCatalog sdfCatalog = new(harness, overrideStore);
        using AssetCatalogService catalog = new(paths, sdfCatalog, harness, overrideStore);
        UnitExportRunner runner = new(paths, catalog, overrideStore);
        UnitForgeApiExecutor apiExecutor = new(paths, encoder, lintAnalyzer);
        SpriteExportService exporter = new(paths, runner, overrideStore, harness, apiExecutor);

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
        using SdfAssetCatalog sdfCatalog = new(harness, overrideStore);
        using AssetCatalogService catalog = new(paths, sdfCatalog, harness, overrideStore);
        UnitExportRunner runner = new(paths, catalog, overrideStore);
        GodotAssetExportService exporter = new(paths, runner, overrideStore, harness, encoder);

        GodotExportRequest req = new()
        {
            UnitId = ParseFlagValue(args, "--unit"),
            OnlyOverridden = args.Any(a => string.Equals(a, "--only-overridden", StringComparison.OrdinalIgnoreCase)),
            OutDir = ParseFlagValue(args, "--out"),
            Force = args.Any(a => string.Equals(a, "--force", StringComparison.OrdinalIgnoreCase)),
        };
        GodotExportResponse res = await exporter.ExportAsync(req).ConfigureAwait(false);
        Console.WriteLine(
            $"Exported {res.ExportedUnits} Godot unit(s) ({res.BakedUnits} baked, {res.CachedUnits} cached, {res.Files.Count} PNGs) in {res.ElapsedMs} ms -> {res.ManifestPath}");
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
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Console.Error.WriteLine($"Studio server notification skipped (port {port}): {ex.Message}");
        }
    }

    private static int ParsePort(string[] args, int fallback)
    {
        int flagIndex = Array.FindIndex(args, static a => string.Equals(a, "--port", StringComparison.OrdinalIgnoreCase));
        if (flagIndex < 0)
        {
            return fallback;
        }

        if (flagIndex + 1 >= args.Length)
        {
            throw new ArgumentException("Flag '--port' requires an integer value between 1 and 65535.", nameof(args));
        }

        string raw = args[flagIndex + 1];
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int port) || port < 1 || port > 65535)
        {
            throw new ArgumentException($"Invalid '--port' value '{raw}': expected an integer between 1 and 65535.", nameof(args));
        }

        return port;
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
