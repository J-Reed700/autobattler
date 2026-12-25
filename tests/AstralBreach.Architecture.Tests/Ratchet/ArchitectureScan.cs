using AstralBreach.Architecture.Tests.Rules;
using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests.Ratchet;

/// <summary>
/// One full evaluation of every rule against the repository plus the baseline it is judged by. Built once
/// per test run (see <see cref="ArchitectureScanFixture"/>). When <see cref="BaselineFile.Mode"/> is
/// <see cref="GoldenMode.Update"/> the baseline is rewritten from the current violations before it is read back.
/// </summary>
internal sealed class ArchitectureScan
{
    /// <summary>
    /// Judges <paramref name="violations"/> against raw baseline lines; <see cref="Run"/> is the entry point.
    /// </summary>
    internal ArchitectureScan(
        string repositoryRoot,
        SourceTree tree,
        IReadOnlyList<Violation> violations,
        IReadOnlyList<string> baselineLines)
    {
        RepositoryRoot = repositoryRoot;
        Tree = tree;
        Violations = violations;
        BaselineEntries = [.. baselineLines.Select(BaselineEntry.Parse)];
        Baseline = BaselineEntries
            .DistinctBy(e => e.Key, StringComparer.Ordinal)
            .ToDictionary(e => e.Key, StringComparer.Ordinal);
    }

    public string RepositoryRoot { get; }

    public SourceTree Tree { get; }

    public IReadOnlyList<Violation> Violations { get; }

    /// <summary>Baseline entries in file order, so format checks can see duplicates and ordering.</summary>
    public IReadOnlyList<BaselineEntry> BaselineEntries { get; }

    /// <summary>Baseline entries by violation key (first occurrence wins; duplicates fail the format check).</summary>
    public IReadOnlyDictionary<string, BaselineEntry> Baseline { get; }

    public static ArchitectureScan Run(string repositoryRoot)
    {
        SourceTree tree = SourceTree.Load(repositoryRoot);
        List<Violation> violations = [.. Evaluate(tree), .. ApplicationApiRule.Check(ApplicationApiRule.LoadApplicationAssembly())];
        if (BaselineFile.Mode == GoldenMode.Update)
        {
            BaselineFile.Write(repositoryRoot, violations.Select(BaselineEntry.Format));
        }

        return new ArchitectureScan(repositoryRoot, tree, violations, BaselineFile.ReadEntries(repositoryRoot));
    }

    /// <summary>All source-scanning rules (everything except the reflection rule).</summary>
    public static IEnumerable<Violation> Evaluate(SourceTree tree) =>
        FileRules.FileLength(tree)
            .Concat(FileRules.TypesPerFile(tree))
            .Concat(FileRules.FolderNamespace(tree))
            .Concat(NamespaceRules.NamespaceTypeNames(tree))
            .Concat(MemberRules.MethodLength(tree))
            .Concat(MemberRules.Complexity(tree))
            .Concat(MemberRules.ParameterCount(tree))
            .Concat(MemberRules.StaticMutableState(tree))
            .Concat(LayerRules.ClientDependency(tree))
            .Concat(LayerRules.InfrastructureDependency(tree))
            .Concat(LayerRules.ArtDependency(tree))
            .Concat(RenderingRules.TextureFilterPolicy(tree))
            .Concat(RenderingRules.HardcodedClientColor(tree))
            .Concat(FailLoudlyRules.EmptyCatchBlock(tree))
            .Concat(FailLoudlyRules.EnumIntegerCast(tree))
            .Concat(FailLoudlyRules.RequiredInitCount(tree))
            .Concat(CycleRules.DomainNamespaceCycles(tree))
            .Concat(DomainModuleRules.DomainModuleOrder(tree));

    public IEnumerable<Violation> ViolationsOf(string rule) =>
        Violations.Where(v => string.Equals(v.Rule, rule, StringComparison.Ordinal));

    public IEnumerable<BaselineEntry> BaselineOf(string rule) =>
        BaselineEntries.Where(e => string.Equals(e.Rule, rule, StringComparison.Ordinal));

    /// <summary>Violations of <paramref name="rule"/> that the baseline does not allow.</summary>
    public IReadOnlyList<Violation> NewViolations(string rule) =>
        [.. ViolationsOf(rule).Where(v => !Baseline.ContainsKey(v.Key)).OrderBy(v => v.Key, StringComparer.Ordinal)];

    /// <summary>Baseline keys of <paramref name="rule"/> that no longer occur: fixed, so the baseline must shrink.</summary>
    public IReadOnlyList<string> StaleEntries(string rule)
    {
        var current = ViolationsOf(rule).Select(v => v.Key).ToHashSet(StringComparer.Ordinal);
        return [.. BaselineOf(rule).Select(e => e.Key).Where(k => !current.Contains(k)).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>
    /// Baselined violations of <paramref name="rule"/> whose measure exceeds the recorded one: they must be split.
    /// </summary>
    public IReadOnlyList<(Violation Current, int Recorded)> GrownViolations(string rule) =>
        MeasureMismatches(rule, (current, recorded) => current > recorded);

    /// <summary>
    /// Baselined violations of <paramref name="rule"/> whose measure is below the recorded one: the baseline must
    /// be regenerated so the improvement is locked in and the violation cannot regrow unnoticed.
    /// </summary>
    public IReadOnlyList<(Violation Current, int Recorded)> ShrunkViolations(string rule) =>
        MeasureMismatches(rule, (current, recorded) => current < recorded);

    /// <summary>Entries without a recorded measure are skipped here and reported by the format check.</summary>
    private List<(Violation Current, int Recorded)> MeasureMismatches(string rule, Func<int, int, bool> mismatch)
    {
        var mismatches = new List<(Violation Current, int Recorded)>();
        foreach (Violation violation in ViolationsOf(rule).OrderBy(v => v.Key, StringComparer.Ordinal))
        {
            int? recorded = Baseline.GetValueOrDefault(violation.Key)?.Measure;
            if (recorded is int value && mismatch(violation.Measure, value))
            {
                mismatches.Add((violation, value));
            }
        }

        return mismatches;
    }
}
