using System.Diagnostics;
using System.Reflection;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Hosts <c>art/unitforge/harness/bin/Debug/net11.0/Harness.dll</c> inside a collectible
/// <see cref="HarnessLoadContext"/> and supports incremental rebuild + hot-reload.
/// </summary>
public sealed class HarnessAssemblyHost : IDisposable
{
    private readonly StudioPaths _paths;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private HarnessPipelineContext? _context;

    /// <summary>Initializes the harness host.</summary>
    public HarnessAssemblyHost(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        _paths = paths;
    }

    /// <summary>Whether <c>Harness.dll</c> is currently loaded.</summary>
    public bool IsLoaded => _context is not null;

    /// <summary>Whether the loaded <c>Harness.dll</c> exposes <c>UnitForgeApi</c>.</summary>
    public bool HasUnitForgeApi => _context?.UnitForgeApiType is not null;

    /// <summary>Executes <paramref name="work"/> synchronously under the harness lock with cwd set to <c>harness/</c>.</summary>
    public async Task<T> RunAsync<T>(Func<HarnessPipelineContext, T> work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            HarnessPipelineContext ctx = EnsureLoadedInternal();
            string previousCwd = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(_paths.HarnessDir);
            try
            {
                return work(ctx);
            }
            finally
            {
                Directory.SetCurrentDirectory(previousCwd);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Runs <c>art/unitforge/scripts/build.sh</c> and reloads <c>Harness.dll</c> cleanly.</summary>
    public async Task<RebuildResultDto> RebuildAsync(CancellationToken cancellationToken = default)
    {
        Stopwatch sw = Stopwatch.StartNew();
        (int exitCode, List<string> lines) = await RunBuildScriptAsync(cancellationToken).ConfigureAwait(false);
        if (exitCode != 0)
        {
            sw.Stop();
            return new RebuildResultDto { Ok = false, ElapsedMs = sw.ElapsedMilliseconds, Diagnostics = lines };
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            UnloadInternal();
            EnsureLoadedInternal();
        }
        finally
        {
            _gate.Release();
        }

        sw.Stop();
        return new RebuildResultDto { Ok = true, ElapsedMs = sw.ElapsedMilliseconds, Diagnostics = lines };
    }

    /// <summary>Attempts to pre-load <c>Harness.dll</c> at startup without failing if not yet built.</summary>
    public bool TryPreload()
    {
        _gate.Wait();
        try
        {
            if (!File.Exists(_paths.HarnessDllPath))
            {
                return false;
            }

            EnsureLoadedInternal();
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _gate.Wait();
        try
        {
            UnloadInternal();
        }
        finally
        {
            _gate.Release();
            _gate.Dispose();
        }
    }

    private HarnessPipelineContext EnsureLoadedInternal()
    {
        if (_context is not null)
        {
            return _context;
        }

        if (!File.Exists(_paths.HarnessDllPath))
        {
            throw new FileNotFoundException($"Harness.dll not found at '{_paths.HarnessDllPath}'. Run build.sh first.");
        }

        HarnessLoadContext alc = new(_paths.HarnessDllPath);
        Assembly asm = alc.LoadMainAssembly(_paths.HarnessDllPath);
        _context = new HarnessPipelineContext(alc, asm);
        return _context;
    }

    private void UnloadInternal()
    {
        if (_context is null)
        {
            return;
        }

        WeakReference weak = new(_context.LoadContext);
        _context.LoadContext.Unload();
        _context = null;

        for (int i = 0; i < 4 && weak.IsAlive; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    private async Task<(int ExitCode, List<string> Lines)> RunBuildScriptAsync(CancellationToken cancellationToken)
    {
        ProcessStartInfo psi = new("/bin/zsh", _paths.BuildScriptPath)
        {
            WorkingDirectory = _paths.UnitForgeDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        using Process proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start build.sh process.");
        string stdout = await proc.StandardOutput.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        string stderr = await proc.StandardError.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        await proc.WaitForExitAsync(cancellationToken).ConfigureAwait(false);

        List<string> lines =
        [
            .. stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            .. stderr.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        ];
        return (proc.ExitCode, lines);
    }
}
