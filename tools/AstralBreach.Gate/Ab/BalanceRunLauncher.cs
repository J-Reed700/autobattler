using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Ab;

/// <summary>Builds the balance runner in a checkout and runs the A/B's balance run there, returning the report it prints.</summary>
internal sealed class BalanceRunLauncher(GateTools tools, LogFolder logs, SlotPool jobs)
{
    private static readonly ImmutableDictionary<string, string> NoEnvironment = ImmutableDictionary<string, string>.Empty;

    /// <summary>
    /// Builds with restore on (a scratch checkout has never been restored) while holding <paramref name="buildOutput"/>,
    /// the lock on the checkout's Debug output, then runs with the checkout's root as the working folder, where the
    /// runner finds the content it loads.
    /// </summary>
    public async Task<string> RunAsync(string root, SlotPool buildOutput, string side, CancellationToken cancellation)
    {
        string project = Path.Combine(root, GateProjects.BalanceRunner);
        using (await HeldSlots.AcquireAsync([buildOutput, jobs], cancellation).ConfigureAwait(false))
        {
            string buildLog = logs.For($"ab-{side}-build");
            Require(await ProcessRunner.RunAsync(Dotnet(root, ["build", project, "-c", BuildConfigurations.Debug, "-nologo", "-v", "q", "-nr:false"]), buildLog, cancellation)
                .ConfigureAwait(false), buildLog);
        }

        using HeldSlots job = await HeldSlots.AcquireAsync([jobs], cancellation).ConfigureAwait(false);
        string runLog = logs.For($"ab-{side}-run");
        string reportPath = Path.Combine(logs.Path, $"ab-{side}.md");
        ImmutableArray<string> run = ["run", "--project", project, "-c", BuildConfigurations.Debug, "--no-build", "--no-launch-profile", "--", .. BalanceRun.Arguments];
        Require(await ProcessRunner.RunWithOutputAsync(Dotnet(root, run), reportPath, runLog, cancellation).ConfigureAwait(false), runLog);
        return await File.ReadAllTextAsync(reportPath, cancellation).ConfigureAwait(false);
    }

    private ProcessSpec Dotnet(string root, ImmutableArray<string> arguments) => new(tools.Dotnet, arguments, root, NoEnvironment);

    private static void Require(ProcessResult result, string log)
    {
        if (!result.Succeeded)
        {
            throw new GateException($"The balance run failed with exit code {result.ExitCode}: {log}");
        }
    }
}
