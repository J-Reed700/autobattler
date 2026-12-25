using System.Diagnostics;

namespace AstralBreach.Gate.Running;

/// <summary>
/// Runs a long command with what it prints going to files. Cancelling kills the command and every process it
/// started, so an interrupted gate leaves no Godot or test host behind.
/// </summary>
internal static class ProcessRunner
{
    /// <summary>Runs the command with everything it prints in the log.</summary>
    public static async Task<ProcessResult> RunAsync(ProcessSpec spec, string logPath, CancellationToken cancellation)
    {
        await using var log = new StreamWriter(logPath) { AutoFlush = true };
        return await RunAsync(spec, log, log, cancellation).ConfigureAwait(false);
    }

    /// <summary>Runs commands one after another into the same log, stopping at the first non-zero exit code.</summary>
    public static async Task<ProcessResult> RunSequenceAsync(IReadOnlyList<ProcessSpec> specs, string logPath, CancellationToken cancellation)
    {
        ArgumentNullException.ThrowIfNull(specs);
        if (specs.Count == 0)
        {
            throw new ArgumentException("At least one command is required.", nameof(specs));
        }

        await using var log = new StreamWriter(logPath) { AutoFlush = true };
        ProcessResult totalResult = await RunAsync(specs[0], log, log, cancellation).ConfigureAwait(false);
        for (int i = 1; i < specs.Count && totalResult.Succeeded; i++)
        {
            ProcessResult next = await RunAsync(specs[i], log, log, cancellation).ConfigureAwait(false);
            totalResult = next with { Took = totalResult.Took + next.Took };
        }

        return totalResult;
    }

    /// <summary>Runs the command with its standard output, which is what it produces, in its own file and the rest in the log.</summary>
    public static async Task<ProcessResult> RunWithOutputAsync(ProcessSpec spec, string outputPath, string logPath, CancellationToken cancellation)
    {
        await using var output = new StreamWriter(outputPath);
        await using var log = new StreamWriter(logPath) { AutoFlush = true };
        return await RunAsync(spec, output, log, cancellation).ConfigureAwait(false);
    }

    private static async Task<ProcessResult> RunAsync(ProcessSpec spec, StreamWriter output, StreamWriter log, CancellationToken cancellation)
    {
        ArgumentNullException.ThrowIfNull(spec);
        var start = new ProcessStartInfo(spec.FileName)
        {
            WorkingDirectory = spec.WorkingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string argument in spec.Arguments)
        {
            start.ArgumentList.Add(argument);
        }

        foreach ((string variable, string value) in spec.Environment)
        {
            start.Environment[variable] = value;
        }

        await log.WriteLineAsync($"$ {spec} (in {spec.WorkingDirectory})").ConfigureAwait(false);
        var clock = Stopwatch.StartNew();
        using Process process = Process.Start(start) ?? throw new GateException($"Could not start {spec.FileName}.");
        var writing = new Lock();
        Task copyingOutput = CopyAsync(process.StandardOutput, output, writing);
        Task copyingErrors = CopyAsync(process.StandardError, log, writing);
        try
        {
            await process.WaitForExitAsync(cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        await Task.WhenAll(copyingOutput, copyingErrors).ConfigureAwait(false);
        await log.WriteLineAsync($"$ exit code {process.ExitCode} after {clock.Elapsed.TotalSeconds:F1} s").ConfigureAwait(false);
        return new ProcessResult(process.ExitCode, clock.Elapsed);
    }

    /// <summary>Copies a stream line by line; the two streams may share a file, so each line is written whole.</summary>
    private static async Task CopyAsync(StreamReader source, StreamWriter target, Lock writing)
    {
        while (await source.ReadLineAsync().ConfigureAwait(false) is { } line)
        {
            lock (writing)
            {
                target.WriteLine(line);
            }
        }
    }
}
