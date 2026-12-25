using AstralBreach.Architecture.Tests.Ratchet;
using AstralBreach.Architecture.Tests.Rules;
using AstralBreach.TestSupport;
using Xunit.Abstractions;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// Fitness functions for docs/ARCHITECTURE.md. Each rule fails on (a) a violation that is not in
/// Baseline/known-violations.txt and (b) a baseline entry that no longer occurs, so the baseline can only
/// shrink. Size-rule entries record the exact measure, and fail on (c) a baselined violation that grew and
/// (d) one that shrank without the baseline being regenerated, so an improvement cannot quietly regrow.
/// Regenerate the baseline with ASTRAL_UPDATE_ARCH_BASELINE=1 after fixing or shrinking violations.
/// </summary>
public sealed class ArchitectureRatchetTests : IClassFixture<ArchitectureScanFixture>
{
    private readonly ArchitectureScanFixture _fixture;
    private readonly ITestOutputHelper _output;

    public ArchitectureRatchetTests(ArchitectureScanFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _output = output;
    }

    private ArchitectureScan Scan => _fixture.Scan;

    public static TheoryData<string> Rules => [.. RuleNames.All];

    public static TheoryData<string> SizeRules => [.. RuleNames.All.Where(RuleNames.SizeRules.Contains)];

    [Theory]
    [MemberData(nameof(Rules))]
    public void RuleHasNoViolationsOutsideTheBaseline(string rule)
    {
        IReadOnlyList<Violation> added = Scan.NewViolations(rule);
        Assert.True(
            added.Count == 0,
            $"{added.Count} new {rule} violation(s). Fix them (docs/ARCHITECTURE.md §3); the baseline only tracks pre-existing debt.\n" +
            string.Join('\n', added.Select(v => $"  {v.Key}\n      {v.Location}  {v.Detail}")));
    }

    [Theory]
    [MemberData(nameof(Rules))]
    public void BaselineHasNoStaleEntries(string rule)
    {
        IReadOnlyList<string> stale = Scan.StaleEntries(rule);
        Assert.True(
            stale.Count == 0,
            $"{stale.Count} {rule} baseline entr(ies) no longer occur — remove them so the ratchet tightens " +
            $"(or regenerate with {BaselineFile.UpdateVariable}=1):\n" + string.Join('\n', stale.Select(k => "  " + k)));
    }

    [Theory]
    [MemberData(nameof(SizeRules))]
    public void BaselinedViolationsDoNotGrow(string rule)
    {
        IReadOnlyList<(Violation Current, int Recorded)> grown = Scan.GrownViolations(rule);
        Assert.True(
            grown.Count == 0,
            $"{grown.Count} baselined {rule} violation(s) grew. A baselined violation may only shrink: split it " +
            "(docs/ARCHITECTURE.md §3) instead of adding to it.\n" + DescribeMismatches(grown));
    }

    [Theory]
    [MemberData(nameof(SizeRules))]
    public void BaselinedMeasuresAreCurrent(string rule)
    {
        IReadOnlyList<(Violation Current, int Recorded)> shrunk = Scan.ShrunkViolations(rule);
        Assert.True(
            shrunk.Count == 0,
            $"{shrunk.Count} baselined {rule} violation(s) shrank. Lock in the improvement: regenerate with " +
            $"{BaselineFile.UpdateVariable}=1.\n" + DescribeMismatches(shrunk));
    }

    [Fact]
    public void BaselineIsSortedUniqueAndWellFormed()
    {
        IReadOnlyList<BaselineEntry> entries = Scan.BaselineEntries;
        var problems = new List<string>();
        problems.AddRange(entries.GroupBy(e => e.Key, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => $"duplicate: {g.Key}"));
        problems.AddRange(entries.Zip(entries.Skip(1))
            .Where(p => string.CompareOrdinal(p.First.Line, p.Second.Line) > 0)
            .Select(p => $"out of order: {p.Second.Line}"));
        problems.AddRange(entries.Where(e => !e.IsWellFormed).Select(e => $"malformed: {e.Line}"));
        Assert.True(
            problems.Count == 0,
            "Entries are rule | path | member, plus | <non-negative measure> exactly for size rules " +
            $"({string.Join(", ", RuleNames.SizeRules.Order(StringComparer.Ordinal))}):\n" + string.Join('\n', problems));
    }

    [Fact]
    public void ViolationKeysAreUniqueAndFreeOfLineNumbers()
    {
        var duplicates = Scan.Violations.GroupBy(v => v.Key, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        Assert.True(duplicates.Count == 0, "Scanner produced colliding keys:\n" + string.Join('\n', duplicates));
        Assert.DoesNotContain(Scan.Violations, v => v.Key.Contains(".cs:", StringComparison.Ordinal));
    }

    /// <summary>Guards the scanner itself: an empty or broken scan would make every rule trivially pass.</summary>
    [Fact]
    public void ScanCoversTheWholeCodebase()
    {
        SourceTree tree = Scan.Tree;
        Assert.True(tree.Files.Count >= 50, $"only {tree.Files.Count} files scanned");
        Assert.NotEmpty(tree.FilesUnder(SourceTree.DomainRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.ApplicationRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.AudioRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.ArtRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.ClientRoot));
        Assert.NotEmpty(tree.FilesUnder("tools/"));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.TestsRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.ArchitectureTestsRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.PixelForgeRoot));
        Assert.NotEmpty(tree.FilesUnder(SourceTree.PixelForgeTestsRoot));
        Assert.DoesNotContain(tree.Files, f => f.RelativePath.Contains("/obj/", StringComparison.Ordinal) || f.RelativePath.Contains("/bin/", StringComparison.Ordinal));
        Assert.All(tree.Files, f => Assert.True(f.Types.Count > 0 || f.HasTopLevelStatements, $"{f.RelativePath}: no declarations found"));
        Assert.True(tree.Files.Sum(f => f.Bodies.Count) > 1500, "suspiciously few method bodies found");
    }

    /// <summary>The fitness functions obey the rules they enforce, with no baseline allowance.</summary>
    [Fact]
    public void ArchitectureTestsHaveNoViolations()
    {
        string[] own =
        [
            .. Scan.Violations
                .Where(v => v.IsIn(SourceTree.ArchitectureTestsRoot))
                .Select(v => $"{v.Key} ({v.Detail})"),
        ];
        Assert.True(own.Length == 0, "Architecture.Tests violates its own rules:\n" + string.Join("\n", own));
        Assert.DoesNotContain(
            Scan.BaselineEntries,
            e => e.Key.Contains(" | " + SourceTree.ArchitectureTestsRoot, StringComparison.Ordinal));
    }

    [Fact]
    public void PrintSummary()
    {
        _output.WriteLine(ArchitectureReport.Summary(Scan));
        _output.WriteLine($"Report: {_fixture.ReportPath}");
        if (BaselineFile.Mode == GoldenMode.Update)
        {
            _output.WriteLine($"Baseline regenerated: {BaselineFile.FullPath(Scan.RepositoryRoot)}");
        }
    }

    private static string DescribeMismatches(IEnumerable<(Violation Current, int Recorded)> mismatches) =>
        string.Join('\n', mismatches.Select(m =>
            $"  {m.Current.Key}: {m.Recorded} -> {m.Current.Measure}\n      {m.Current.Location}  {m.Current.Detail}"));
}
