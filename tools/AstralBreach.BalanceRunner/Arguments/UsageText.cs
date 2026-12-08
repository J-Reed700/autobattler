using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>The line that follows a command-line error.</summary>
internal static class UsageText
{
    public static string Line { get; } =
        "Usage: AstralBreach.BalanceRunner [--suite encounters|units|cards|drafts|all] [--trials N] [--mode tactical|blitz|both] " +
        $"[--act {string.Join('|', Enumerable.Range(RunActs.First, RunActs.Total - RunActs.First + 1))}|all] [--depth N]";
}
