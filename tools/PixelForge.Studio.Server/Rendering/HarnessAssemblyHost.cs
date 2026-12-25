using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Hosts <c>art/unitforge/harness/bin/Debug/net11.0/Harness.dll</c> inside a collectible
/// <see cref="HarnessLoadContext"/> and supports serialized incremental rebuild + hot-reload.
/// </summary>
public sealed class HarnessAssemblyHost : IDisposable
{
    private const string SdkDotnetPath = "/usr/local/share/dotnet/dotnet";

    private readonly StudioPaths _paths;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly SemaphoreSlim _rebuildGate = new(1, 1);
    private HarnessPipelineContext? _context;

    /// <summary>Initializes the harness host.</summary>
    public HarnessAssemblyHost(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        _paths = paths;
    }

    /// <summary>Raised whenever <c>Harness.dll</c> is rebuilt and reloaded.</summary>
    public event Action? Reloaded;

    /// <summary>Whether <c>Harness.dll</c> is currently loaded.</summary>
    public bool IsLoaded => _context is not null;

    /// <summary>Whether the loaded <c>Harness.dll</c> exposes <c>UnitForgeApi</c>.</summary>
    public bool HasUnitForgeApi => _context?.UnitForgeApiType is not null;

    /// <summary>Returns ordered <c>ToneKind</c> and <c>MaterialSlot</c> enum names from the loaded harness.</summary>
    public (IReadOnlyList<string> ToneKinds, IReadOnlyList<string> MaterialSlots) GetEnumMetadata()
    {
        HarnessPipelineContext? ctx = _context;
        return ctx is null ? ([], []) : (ctx.ToneKinds, ctx.MaterialSlots);
    }

    /// <summary>Executes <paramref name="work"/> synchronously under the harness lock without changing process cwd.</summary>
    public async Task<T> RunAsync<T>(Func<HarnessPipelineContext, T> work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            HarnessPipelineContext ctx = EnsureLoadedInternal();
            return work(ctx);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Builds <c>Harness.csproj</c> and reloads <c>Harness.dll</c> under a serialized rebuild lock.</summary>
    public async Task<RebuildResultDto> RebuildAsync(CancellationToken cancellationToken = default)
    {
        await _rebuildGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Stopwatch sw = Stopwatch.StartNew();
            (int exitCode, List<string> lines) = await RunDotnetBuildAsync(cancellationToken).ConfigureAwait(false);
            if (exitCode != 0)
            {
                sw.Stop();
                return new RebuildResultDto { Ok = false, ElapsedMs = sw.ElapsedMilliseconds, Diagnostics = lines };
            }

            await ReloadContextAsync(cancellationToken).ConfigureAwait(false);
            sw.Stop();
            return new RebuildResultDto { Ok = true, ElapsedMs = sw.ElapsedMilliseconds, Diagnostics = lines };
        }
        finally
        {
            _rebuildGate.Release();
        }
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
        catch (Exception ex) when (ex is IOException or BadImageFormatException or InvalidOperationException)
        {
            Console.Error.WriteLine($"Harness preload skipped: {ex.Message}");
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
            _rebuildGate.Dispose();
        }
    }

    private async Task ReloadContextAsync(CancellationToken cancellationToken)
    {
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

        Reloaded?.Invoke();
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

    private async Task<(int ExitCode, List<string> Lines)> RunDotnetBuildAsync(CancellationToken cancellationToken)
    {
        string? configured = Environment.GetEnvironmentVariable("DOTNET");
        string dotnetExe = string.IsNullOrWhiteSpace(configured) ? SdkDotnetPath : configured;
        if (!File.Exists(dotnetExe))
        {
            throw new FileNotFoundException($"dotnet SDK executable not found at '{dotnetExe}' (set DOTNET to SDK 11).", dotnetExe);
        }

        ProcessStartInfo psi = new(dotnetExe)
        {
            WorkingDirectory = _paths.HarnessDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        psi.Environment["DOTNET_CLI_USE_MSBUILD_SERVER"] = "0";
        AddBuildArguments(psi.ArgumentList);

        using Process proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start dotnet build process.");
        Task<string> stdoutTask = proc.StandardOutput.ReadToEndAsync(cancellationToken);
        Task<string> stderrTask = proc.StandardError.ReadToEndAsync(cancellationToken);
        await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);
        await proc.WaitForExitAsync(cancellationToken).ConfigureAwait(false);

        List<string> lines =
        [
            .. stdoutTask.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            .. stderrTask.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        ];
        return (proc.ExitCode, lines);
    }

    private void AddBuildArguments(Collection<string> args)
    {
        args.Add("build");
        args.Add("-c");
        args.Add("Debug");
        args.Add("-v");
        args.Add("q");
        args.Add("-nologo");
        args.Add("-p:BuildProjectReferences=false");
        string assetsJson = Path.Combine(_paths.HarnessDir, "obj", "project.assets.json");
        if (File.Exists(assetsJson))
        {
            args.Add("--no-restore");
        }
    }
}
