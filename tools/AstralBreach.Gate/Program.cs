using AstralBreach.Gate.Cli;
using AstralBreach.Gate.Commands;

namespace AstralBreach.Gate;

/// <summary>
/// The verification gate behind tools/gate.sh. Ctrl-C cancels the run: every process it started is killed, and the
/// passes of the steps that finished are still recorded.
/// </summary>
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, press) =>
        {
            press.Cancel = true;
            cancellation.Cancel();
        };
        try
        {
            return await DispatchAsync(ArgumentParser.Parse(args), cancellation.Token).ConfigureAwait(false);
        }
        catch (GateException problem)
        {
            await Console.Error.WriteLineAsync($"gate: {problem.Message}").ConfigureAwait(false);
            return ExitCodes.Unusable;
        }
    }

    private static async Task<int> DispatchAsync(GateRequest request, CancellationToken cancellation)
    {
        switch (request)
        {
            case HelpRequest:
                Console.WriteLine(UsageText.Text);
                return ExitCodes.Passed;
            case UsageError error:
                Console.Error.WriteLine($"gate: {error.Problem}\n{UsageText.Text}");
                return ExitCodes.Unusable;
            case ListRequest:
                return new ListCommand(Workspace.Load(Environment.CurrentDirectory), Console.Out).Run();
            case ExplainRequest explain:
                return new ExplainCommand(Workspace.Load(Environment.CurrentDirectory), Console.Out).Run(explain.Path);
            case ChangeRunRequest:
                EnvironmentGuard.RequireCheckingMode();
                return await Run().ForChangeAsync(cancellation).ConfigureAwait(false);
            case FullRunRequest:
                EnvironmentGuard.RequireCheckingMode();
                return await Run().FullAsync(cancellation).ConfigureAwait(false);
            case AbRequest:
                EnvironmentGuard.RequireCheckingMode();
                return await new AbCommand(Workspace.Load(Environment.CurrentDirectory), GateTools.FromEnvironment(), Console.Out)
                    .RunAsync(cancellation).ConfigureAwait(false);
            default:
                throw new InvalidOperationException($"Unknown request {request}.");
        }
    }

    private static RunCommand Run() => new(Workspace.Load(Environment.CurrentDirectory), GateTools.FromEnvironment(), Console.Out);
}
