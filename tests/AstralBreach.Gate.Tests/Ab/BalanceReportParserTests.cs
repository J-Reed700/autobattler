using AstralBreach.Gate.Ab;

namespace AstralBreach.Gate.Tests.Ab;

public sealed class BalanceReportParserTests
{
    private const string Report = """
        # Balance Report (5 trials/cell, act all, 54.13s)

        | Commander | Mode | Act | Encounter | Tier | Win% | Status |
        | --- | --- | ---: | --- | --- | ---: | --- |
        | vaelis | Tactical | 1 | enc_01 | Skirmish | 100.0% | TOO EASY (>95%) |

        ## Commander Parity Diagnostic

        Legend: DEAD means never played.
        | Commander | Overall | Parity Status |
        | --- | ---: | --- |
        | vaelis | 64.7% | PARITY OK |
        """;

    [Fact]
    public void TablesTakeTheirSectionFromTheHeadingsWithTheTimingDropped()
    {
        BalanceReport report = BalanceReportParser.Parse(Report);

        Assert.Equal(["Balance Report (5 trials/cell, act all)", "Balance Report (5 trials/cell, act all) › Commander Parity Diagnostic"], report.Tables.Select(table => table.Section));
        Assert.Equal<string>(["vaelis", "Tactical", "1", "enc_01", "Skirmish", "100.0%", "TOO EASY (>95%)"], report.Tables[0].Rows[0]);
    }

    [Fact]
    public void LinesOutsideTablesAreNotesOfTheirSection() =>
        Assert.Equal(
            new ReportNote("Balance Report (5 trials/cell, act all) › Commander Parity Diagnostic", "Legend: DEAD means never played."),
            Assert.Single(BalanceReportParser.Parse(Report).Notes));

    [Fact]
    public void ATopHeadingStartsAFreshSection()
    {
        BalanceReport report = BalanceReportParser.Parse("# One\n## Sub\n# Two, 3.5s)\nnote\n");

        Assert.Equal("Two)", Assert.Single(report.Notes).Section);
    }

    [Fact]
    public void ATableWithoutASeparatorRowThrows() =>
        Assert.Throws<GateException>(() => BalanceReportParser.Parse("| Commander | Win% |\n| vaelis | 1% |\n"));

    [Fact]
    public void ARowWithTheWrongNumberOfCellsThrows() =>
        Assert.Throws<GateException>(() => BalanceReportParser.Parse("| Commander | Win% |\n| --- | ---: |\n| vaelis |\n"));
}
