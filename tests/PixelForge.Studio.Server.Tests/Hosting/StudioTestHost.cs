using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Hosting;

/// <summary>Ephemeral Kestrel host wrapper for HTTP integration tests against Studio endpoints.</summary>
public sealed class StudioTestHost : IAsyncDisposable
{
    private readonly WebApplication _app;
    private readonly string? _tempRoot;
    private readonly BuiltHarnessFixture? _harnessFixture;

    private StudioTestHost(
        WebApplication app,
        HttpClient client,
        StudioPaths paths,
        string? tempRoot,
        BuiltHarnessFixture? harnessFixture)
    {
        _app = app;
        Client = client;
        Paths = paths;
        _tempRoot = tempRoot;
        _harnessFixture = harnessFixture;
    }

    /// <summary>Configured <see cref="HttpClient"/> pointing at the ephemeral test server.</summary>
    public HttpClient Client { get; }

    /// <summary>Resolved <see cref="StudioPaths"/> used by this host instance.</summary>
    public StudioPaths Paths { get; }

    /// <summary>Starts a Studio Server test instance rooted either at a temp tree or the live repo.</summary>
    public static async Task<StudioTestHost> StartAsync(bool useRealRepo = false)
    {
        string? tempRoot = null;
        string root = useRealRepo ? StudioPaths.FindRepoRoot() : CreateTempRepoRoot(out tempRoot);
        StudioPaths basePaths = new(root);
        BuiltHarnessFixture? harnessFixture = useRealRepo ? BuiltHarnessFixture.EnsureBuilt(basePaths) : null;
        StudioPaths paths = harnessFixture is null ? basePaths : new StudioPaths(root, harnessFixture.HarnessDllPath);
        return await StartHostAsync(paths, tempRoot, harnessFixture).ConfigureAwait(false);
    }

    /// <summary>
    /// Starts a Studio Server on a temp tree that has <paramref name="unitsTxt"/> as its unit list and the real built harness,
    /// so a test can save overrides and export without touching the live repo's files.
    /// </summary>
    public static async Task<StudioTestHost> StartWithHarnessAsync(string unitsTxt)
    {
        string root = CreateTempRepoRoot(out string tempRoot);
        File.WriteAllText(Path.Combine(root, "art", "unitforge", "units.txt"), unitsTxt);
        BuiltHarnessFixture harnessFixture = BuiltHarnessFixture.EnsureBuilt(new StudioPaths(StudioPaths.FindRepoRoot()));
        StudioPaths paths = new(root, harnessFixture.HarnessDllPath);
        return await StartHostAsync(paths, tempRoot, harnessFixture).ConfigureAwait(false);
    }

    private static async Task<StudioTestHost> StartHostAsync(StudioPaths paths, string? tempRoot, BuiltHarnessFixture? harnessFixture)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        Program.ConfigureStudioServices(builder.Services, paths);

        WebApplication app = builder.Build();
        app.UseWebSockets();
        app.MapStudioEndpoints(paths);
        if (harnessFixture is not null)
        {
            app.Services.GetRequiredService<HarnessAssemblyHost>().TryPreload();
        }

        await app.StartAsync().ConfigureAwait(false);

        IServer server = app.Services.GetRequiredService<IServer>();
        IServerAddressesFeature addresses = server.Features.Get<IServerAddressesFeature>()
            ?? throw new InvalidOperationException("Server addresses feature unavailable.");
        Uri baseAddress = new(addresses.Addresses.First());
        HttpClient client = new() { BaseAddress = baseAddress };

        return new StudioTestHost(app, client, paths, tempRoot, harnessFixture);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _app.StopAsync().ConfigureAwait(false);
        await _app.DisposeAsync().ConfigureAwait(false);
        _harnessFixture?.Dispose();
        if (_tempRoot is not null && Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    private static string CreateTempRepoRoot(out string tempRoot)
    {
        tempRoot = Path.Combine(Path.GetTempPath(), $"pfs_http_{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(tempRoot, "art", "unitforge", "harness"));
        Directory.CreateDirectory(Path.Combine(tempRoot, "art", "unitforge", "overrides"));
        Directory.CreateDirectory(Path.Combine(tempRoot, "art", "unitforge", "reviews", "inbox"));
        Directory.CreateDirectory(Path.Combine(tempRoot, "art", "unitforge", "reviews", "outbox"));
        Directory.CreateDirectory(Path.Combine(tempRoot, "data", "art_overrides"));
        Directory.CreateDirectory(Path.Combine(tempRoot, "src", "AstralBreach.Client", "Assets", "Units"));
        File.WriteAllText(Path.Combine(tempRoot, "AstralBreach.slnx"), "<Solution />");
        File.WriteAllText(Path.Combine(tempRoot, "art", "unitforge", "units.txt"), "knight:1:A:0.30\n");
        Directory.CreateDirectory(Path.Combine(tempRoot, "art", "unitforge", "assets"));
        // The harness reads the rig beside its own sources, never this tree's; the export only needs the file to exist to fingerprint it.
        File.WriteAllText(new StudioPaths(tempRoot).RigPath, "rig");
        File.WriteAllText(Path.Combine(tempRoot, "data", "units.json"), "[]");
        return tempRoot;
    }
}
