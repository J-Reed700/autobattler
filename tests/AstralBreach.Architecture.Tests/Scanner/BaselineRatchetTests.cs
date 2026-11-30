using AstralBreach.Architecture.Tests.Ratchet;
using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>The baseline format and the "baselined size violations may not grow" ratchet, on synthetic data.</summary>
public sealed class BaselineRatchetTests
{
    private const string FilePath = "src/X/S.cs";
    private const string Member = "S.Long(0)";

    private static Violation LongMethod(int lines) =>
        new(RuleNames.MethodLength, FilePath, Member, $"{lines} lines", Line: 7, Measure: lines);

    private static ArchitectureScan Judge(Violation current, params string[] baseline) =>
        new("/repo", SourceTree.FromSources([], []), [current], baseline);

    [Fact]
    public void GrowthOfABaselinedSizeViolationIsReported()
    {
        ArchitectureScan scan = Judge(LongMethod(61), "MethodLength | src/X/S.cs | S.Long(0) | 60");
        (Violation current, int recorded) = Assert.Single(scan.GrownViolations(RuleNames.MethodLength));
        Assert.Equal(60, recorded);
        Assert.Equal(61, current.Measure);
        Assert.Empty(scan.ShrunkViolations(RuleNames.MethodLength));
        Assert.Empty(scan.NewViolations(RuleNames.MethodLength));
        Assert.Empty(scan.StaleEntries(RuleNames.MethodLength));
    }

    [Fact]
    public void ShrinkOfABaselinedSizeViolationMustBeLockedIn()
    {
        ArchitectureScan scan = Judge(LongMethod(45), "MethodLength | src/X/S.cs | S.Long(0) | 60");
        (Violation current, int recorded) = Assert.Single(scan.ShrunkViolations(RuleNames.MethodLength));
        Assert.Equal(60, recorded);
        Assert.Equal(45, current.Measure);
        Assert.Empty(scan.GrownViolations(RuleNames.MethodLength));
        Assert.Empty(scan.NewViolations(RuleNames.MethodLength));
        Assert.Empty(scan.StaleEntries(RuleNames.MethodLength));
    }

    [Fact]
    public void AnUnchangedSizeViolationPasses()
    {
        ArchitectureScan scan = Judge(LongMethod(60), "MethodLength | src/X/S.cs | S.Long(0) | 60");
        Assert.Empty(scan.GrownViolations(RuleNames.MethodLength));
        Assert.Empty(scan.ShrunkViolations(RuleNames.MethodLength));
        Assert.Empty(scan.NewViolations(RuleNames.MethodLength));
        Assert.Empty(scan.StaleEntries(RuleNames.MethodLength));
    }

    [Fact]
    public void MatchingIgnoresTheMeasureColumn()
    {
        ArchitectureScan scan = Judge(LongMethod(50), "MethodLength | src/X/S.cs | S.Other(0) | 60");
        Assert.Equal(
            ["MethodLength | src/X/S.cs | S.Long(0)"],
            scan.NewViolations(RuleNames.MethodLength).Select(v => v.Key));
        Assert.Equal(["MethodLength | src/X/S.cs | S.Other(0)"], scan.StaleEntries(RuleNames.MethodLength));
    }

    [Fact]
    public void FormatAppendsTheMeasureOnlyForSizeRules()
    {
        Assert.Equal("MethodLength | src/X/S.cs | S.Long(0) | 61", BaselineEntry.Format(LongMethod(61)));
        Assert.Equal(
            "ClientDependency | src/X/S.cs | AstralBreach.Domain.Run",
            BaselineEntry.Format(new Violation(RuleNames.ClientDependency, FilePath, "AstralBreach.Domain.Run", "detail", Line: 3)));
    }

    [Theory]
    [InlineData("MethodLength | src/X/S.cs | S.Long(0) | 60")]
    [InlineData("FileLength | src/X/S.cs | (file) | 0")]
    [InlineData("ClientDependency | src/X/S.cs | AstralBreach.Domain.Run")]
    public void WellFormedEntriesAreAccepted(string line) => Assert.True(BaselineEntry.Parse(line).IsWellFormed);

    [Theory]
    [InlineData("ClientDependency | src/X/S.cs | AstralBreach.Domain.Run | 3")]
    [InlineData("MethodLength | src/X/S.cs | S.Long(0)")]
    [InlineData("MethodLength | src/X/S.cs | S.Long(0) | -1")]
    [InlineData("MethodLength | src/X/S.cs | S.Long(0) | sixty")]
    [InlineData("MethodLength | src/X/S.cs | S.Long(0) | 60 | 2")]
    [InlineData("Unknown | src/X/S.cs | S.Long(0)")]
    [InlineData("ClientDependency | src/X/S.cs")]
    public void MalformedEntriesAreRejected(string line) => Assert.False(BaselineEntry.Parse(line).IsWellFormed);
}
