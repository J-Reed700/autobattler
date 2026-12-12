using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Fingerprints;

/// <summary>
/// A step's fingerprint in one state of the repository: what it runs, the tools it runs with, the gate's own source,
/// and every input file it reads (sorted, so declaration order does not matter, and each once).
/// </summary>
internal sealed class FingerprintCalculator(RepositorySnapshot snapshot, Toolchain toolchain, Fingerprint gateSource)
{
    private const string Absent = "absent";

    /// <summary>
    /// The fingerprint of <paramref name="step"/>, reading also <paramref name="unaccounted"/>: changed paths no input
    /// claims, which any step might read. Each counts present or absent, so a pass recorded while one was unaccounted
    /// for matches neither a run without it nor a run with it in another state.
    /// </summary>
    public Fingerprint Of(Step step, ImmutableArray<string> unaccounted)
    {
        ArgumentNullException.ThrowIfNull(step);
        IEnumerable<string> header =
        [
            $"step {step.Id}",
            $"action {step.Action.Describe()}",
            $"dotnet {toolchain.Dotnet}",
            .. step.UsesGodot ? [$"godot {toolchain.Godot}"] : Array.Empty<string>(),
            $"gate {gateSource}",
        ];
        IEnumerable<string> files = step.Inputs.SelectMany(input => input.Spec.FingerprintLines(snapshot))
            .Concat(unaccounted.Select(path => $"unaccounted {path} {(snapshot.Contains(path) ? snapshot.BlobOf(path) : Absent)}"))
            .Distinct()
            .Order(StringComparer.Ordinal);
        return Fingerprint.Of(header.Concat(files));
    }
}
