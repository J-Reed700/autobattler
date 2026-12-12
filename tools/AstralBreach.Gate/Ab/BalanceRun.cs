using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// The balance run an A/B compares: every suite, act and mode, at the trial count that keeps a side to minutes. Its
/// fingerprint covers what the runner builds from and reads, so a side whose inputs match an earlier run reuses that
/// run's report.
/// </summary>
internal static class BalanceRun
{
    public static readonly ImmutableArray<string> Arguments = ["--suite", "all", "--trials", "5", "--mode", "both", "--act", "all"];

    public static Fingerprint FingerprintOf(RepositorySnapshot snapshot, Toolchain toolchain)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(toolchain);
        IEnumerable<string> files = new BuildInputs(snapshot, DeclaredInputs.RunTimeReads)
            .ToRun(GateProjects.BalanceRunner)
            .SelectMany(input => input.Spec.FingerprintLines(snapshot))
            .Distinct()
            .Order(StringComparer.Ordinal);
        return Fingerprint.Of([$"balance run {string.Join(' ', Arguments)}", $"dotnet {toolchain.Dotnet}", .. files]);
    }
}
