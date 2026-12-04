using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Hosted background watcher monitoring <c>art/unitforge/harness/**/*.cs</c> and <c>art/unitforge/units.txt</c>,
/// triggering a debounced harness rebuild and WebSocket <c>harness_reloaded</c> broadcast on changes.
/// </summary>
public sealed class HarnessFileWatcher : IHostedService, IDisposable
{
    private const int DebounceMs = 700;
    private readonly StudioPaths _paths;
    private readonly HarnessAssemblyHost _harness;
    private readonly StudioWebSocketHub _ws;
    private readonly Lock _timerLock = new();
    private FileSystemWatcher? _harnessWatcher;
    private FileSystemWatcher? _unitsWatcher;
    private Timer? _debounceTimer;
    private int _rebuildRunning;
    private int _pendingRebuild;

    /// <summary>Initializes the file watcher service.</summary>
    public HarnessFileWatcher(
        StudioPaths paths,
        HarnessAssemblyHost harness,
        StudioWebSocketHub ws)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(ws);
        _paths = paths;
        _harness = harness;
        _ws = ws;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (Directory.Exists(_paths.HarnessDir))
        {
            _harnessWatcher = CreateWatcher(_paths.HarnessDir, "*.cs", includeSubdirectories: true);
        }

        if (Directory.Exists(_paths.UnitForgeDir))
        {
            _unitsWatcher = CreateWatcher(_paths.UnitForgeDir, "units.txt", includeSubdirectories: false);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken)
    {
        DisposeWatchers();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public void Dispose() => DisposeWatchers();

    private FileSystemWatcher CreateWatcher(string directory, string filter, bool includeSubdirectories)
    {
        FileSystemWatcher watcher = new(directory, filter)
        {
            IncludeSubdirectories = includeSubdirectories,
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
            EnableRaisingEvents = true,
        };
        watcher.Changed += OnFileEvent;
        watcher.Created += OnFileEvent;
        watcher.Deleted += OnFileEvent;
        watcher.Renamed += OnRenamedEvent;
        return watcher;
    }

    private void OnFileEvent(object sender, FileSystemEventArgs e) => ScheduleIfRelevant(e.FullPath);

    private void OnRenamedEvent(object sender, RenamedEventArgs e) => ScheduleIfRelevant(e.FullPath);

    private void ScheduleIfRelevant(string fullPath)
    {
        if (IsIgnoredPath(fullPath))
        {
            return;
        }

        lock (_timerLock)
        {
            _debounceTimer?.Dispose();
            _debounceTimer = new Timer(_ => _ = TriggerRebuildAsync(), null, DebounceMs, Timeout.Infinite);
        }
    }

    private async Task TriggerRebuildAsync()
    {
        if (Interlocked.Exchange(ref _rebuildRunning, 1) == 1)
        {
            Interlocked.Exchange(ref _pendingRebuild, 1);
            return;
        }

        try
        {
            do
            {
                Interlocked.Exchange(ref _pendingRebuild, 0);
                await RunSingleRebuildAsync().ConfigureAwait(false);
            }
            while (Interlocked.CompareExchange(ref _pendingRebuild, 0, 1) == 1);
        }
        finally
        {
            Interlocked.Exchange(ref _rebuildRunning, 0);
            if (Interlocked.CompareExchange(ref _pendingRebuild, 0, 1) == 1)
            {
                _ = TriggerRebuildAsync();
            }
        }
    }

    private async Task RunSingleRebuildAsync()
    {
        try
        {
            RebuildResultDto result = await _harness.RebuildAsync(CancellationToken.None).ConfigureAwait(false);
            await _ws.BroadcastAsync("harness_reloaded", new
            {
                ok = result.Ok,
                elapsedMs = result.ElapsedMs,
                diagnostics = result.Diagnostics,
            }, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException)
        {
            Console.Error.WriteLine($"Harness auto-rebuild failed: {ex.Message}");
        }
    }

    private static bool IsIgnoredPath(string fullPath)
    {
        string normalized = fullPath.Replace('\\', '/');
        return normalized.Contains("/bin/", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("/obj/", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("/renders/", StringComparison.OrdinalIgnoreCase);
    }

    private void DisposeWatchers()
    {
        lock (_timerLock)
        {
            _debounceTimer?.Dispose();
            _debounceTimer = null;
        }

        _harnessWatcher?.Dispose();
        _harnessWatcher = null;
        _unitsWatcher?.Dispose();
        _unitsWatcher = null;
    }
}
