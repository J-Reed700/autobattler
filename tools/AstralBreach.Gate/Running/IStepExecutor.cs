using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Running;

/// <summary>Starts the processes the scheduler orders, each writing to the log it names.</summary>
internal interface IStepExecutor
{
    Task<ProcessResult> RestoreAsync(string log, CancellationToken cancellation);

    Task<ProcessResult> BuildAsync(BuildTarget target, string log, CancellationToken cancellation);

    Task<ProcessResult> TestAsync(BuildTarget target, string log, CancellationToken cancellation);

    Task<ProcessResult> PlayAsync(GodotScript script, string log, CancellationToken cancellation);
}
