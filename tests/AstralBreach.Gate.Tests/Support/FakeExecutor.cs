using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Tests.Support;

/// <summary>
/// Stands in for dotnet and Godot: records each command it is asked to run, fails the ones named, and tracks how
/// many builds of one configuration and how many Godot runs were in flight at once.
/// </summary>
internal sealed class FakeExecutor(params string[] failing) : IStepExecutor
{
    private static readonly TimeSpan Work = TimeSpan.FromMilliseconds(30);
    private readonly Lock _lock = new();
    private readonly List<string> _commands = [];
    private readonly Dictionary<string, int> _running = [];
    private readonly Dictionary<string, int> _peaks = [];

    public ImmutableArray<string> Commands
    {
        get
        {
            lock (_lock)
            {
                return [.. _commands];
            }
        }
    }

    /// <summary>Runs as each build starts, before its work, to look at what the scheduler holds at that moment.</summary>
    public Func<BuildTarget, Task> OnBuild { get; init; } = _ => Task.CompletedTask;

    /// <summary>Runs as each test starts, before its work, to look at what the scheduler holds at that moment.</summary>
    public Func<BuildTarget, Task> OnTest { get; init; } = _ => Task.CompletedTask;

    public int PeakOf(string kind)
    {
        lock (_lock)
        {
            return _peaks.GetValueOrDefault(kind);
        }
    }

    public Task<ProcessResult> RestoreAsync(string log, CancellationToken cancellation) => RunAsync("restore", "restore", cancellation);

    public async Task<ProcessResult> BuildAsync(BuildTarget target, string log, CancellationToken cancellation)
    {
        await OnBuild(target).ConfigureAwait(false);
        return await RunAsync($"build {target}", $"build {target.Configuration}", cancellation).ConfigureAwait(false);
    }

    public async Task<ProcessResult> TestAsync(BuildTarget target, string log, CancellationToken cancellation)
    {
        await OnTest(target).ConfigureAwait(false);
        return await RunAsync($"test {target}", "test", cancellation).ConfigureAwait(false);
    }

    public Task<ProcessResult> PlayAsync(GodotScript script, string log, CancellationToken cancellation) =>
        RunAsync($"play {string.Join(' ', script.Arguments)}", "godot", cancellation);

    private async Task<ProcessResult> RunAsync(string command, string kind, CancellationToken cancellation)
    {
        lock (_lock)
        {
            _commands.Add(command);
            _running[kind] = _running.GetValueOrDefault(kind) + 1;
            _peaks[kind] = Math.Max(_peaks.GetValueOrDefault(kind), _running[kind]);
        }

        try
        {
            await Task.Delay(Work, cancellation).ConfigureAwait(false);
        }
        finally
        {
            lock (_lock)
            {
                _running[kind]--;
            }
        }

        return new ProcessResult(failing.Contains(command) ? 1 : 0, Work);
    }
}
