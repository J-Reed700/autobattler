using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Fingerprints;

/// <summary>
/// The gate's own source, which decides what each step reads and runs: a change to it voids every recorded pass, and
/// a branch that changes it reaches every step.
/// </summary>
internal static class GateSource
{
    public const string EntryScript = "tools/gate.sh";

    /// <summary>What building the gate reads, and the script that builds and starts it.</summary>
    public static ImmutableArray<InputSpec> Inputs(RepositorySnapshot snapshot) =>
        [.. new BuildInputs(snapshot, []).ToBuild(GateProjects.Gate).Select(input => input.Spec), new FileInput(EntryScript)];

    public static Fingerprint Hash(RepositorySnapshot snapshot) =>
        Fingerprint.Of(Inputs(snapshot).SelectMany(spec => spec.FingerprintLines(snapshot)).Distinct().Order(StringComparer.Ordinal));
}
