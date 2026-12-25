using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Running;

/// <summary>Starts the gate's commands, each writing to the log it is given.</summary>
internal sealed class CommandExecutor(CommandLines commands) : IStepExecutor
{
    public Task<ProcessResult> RestoreAsync(string log, CancellationToken cancellation) =>
        ProcessRunner.RunSequenceAsync([commands.Restore(), commands.Restore(GateProjects.PixelForgeTests)], log, cancellation);

    public Task<ProcessResult> BuildAsync(BuildTarget target, string log, CancellationToken cancellation) =>
        ProcessRunner.RunAsync(commands.Build(target), log, cancellation);

    public Task<ProcessResult> TestAsync(BuildTarget target, string log, CancellationToken cancellation) =>
        ProcessRunner.RunAsync(commands.Test(target), log, cancellation);

    public Task<ProcessResult> PlayAsync(GodotScript script, string log, CancellationToken cancellation) =>
        ProcessRunner.RunAsync(commands.Play(script), log, cancellation);
}
