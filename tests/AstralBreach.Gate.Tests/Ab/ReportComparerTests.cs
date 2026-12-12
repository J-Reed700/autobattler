using AstralBreach.Gate.Ab;

namespace AstralBreach.Gate.Tests.Ab;

public sealed class ReportComparerTests
{
    private const string Header = "| Commander | Mode | Act | Encounter | Tier | Win% | Status |\n| --- | --- | --- | --- | --- | --- | --- |\n";

    private static BalanceReport Report(string heading, params string[] rows) =>
        BalanceReportParser.Parse($"# {heading}\n\n{Header}{string.Concat(rows.Select(row => row + "\n"))}");

    private static BalanceReport Matrix(params string[] rows) => Report("Matrix (5 trials, 10.00s)", rows);

    [Fact]
    public void RowsThatOnlySwapPlacesAndATimingThatDiffersAreNoChange()
    {
        BalanceReport baseReport = Report("Matrix (5 trials, 10.00s)", "| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |", "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |");
        BalanceReport tipReport = Report("Matrix (5 trials, 99.99s)", "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |", "| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |");

        Assert.True(ReportComparer.Compare(baseReport, tipReport).None);
    }

    [Fact]
    public void ARowIsMatchedByItsKeysAndItsChangedCellsAreListed()
    {
        ReportDifferences differences = ReportComparer.Compare(
            Matrix("| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |", "| vaelis | Blitz | 1 | enc_01 | Skirmish | 50% | BALANCED |"),
            Matrix("| vaelis | Blitz | 1 | enc_01 | Skirmish | 50% | BALANCED |", "| vaelis | Tactical | 1 | enc_01 | Skirmish | 97% | TOO EASY (>95%) |"));

        RowChange change = Assert.Single(differences.Changed);
        Assert.Equal("vaelis | Tactical | 1 | enc_01 | Skirmish", change.Row.Key);
        Assert.Equal<CellChange>([new CellChange("Win%", "80%", "97%"), new CellChange("Status", "BALANCED", "TOO EASY (>95%)")], change.Cells);
    }

    [Fact]
    public void AChangedRatingIsAFlipAndAChangedFigureIsNot()
    {
        ReportDifferences differences = ReportComparer.Compare(
            Matrix("| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |", "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |"),
            Matrix("| vaelis | Tactical | 1 | enc_01 | Skirmish | 97% | TOO EASY (>95%) |", "| kaelen | Tactical | 1 | enc_01 | Skirmish | 61% | BALANCED |"));

        (RowKey row, CellChange cell) = Assert.Single(differences.Flips);
        Assert.StartsWith("vaelis", row.Key, StringComparison.Ordinal);
        Assert.Equal("Status", cell.Column);
    }

    [Fact]
    public void RowsTablesAndNotesOnOneSideOnlyAreListed()
    {
        BalanceReport baseReport = BalanceReportParser.Parse(
            $"# Matrix\nold note\n{Header}| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |\n\n# Gone\n| CardId | Status |\n| --- | --- |\n| ember | DEAD |\n");
        BalanceReport tipReport = BalanceReportParser.Parse($"# Matrix\nnew note\n{Header}| vaelis | Tactical | 1 | enc_02 | Skirmish | 80% | BALANCED |\n");

        ReportDifferences differences = ReportComparer.Compare(baseReport, tipReport);

        Assert.Equal("vaelis | Tactical | 1 | enc_01 | Skirmish", Assert.Single(differences.OnlyInBase).Key);
        Assert.Equal("vaelis | Tactical | 1 | enc_02 | Skirmish", Assert.Single(differences.OnlyInTip).Key);
        Assert.Equal("Gone [CardId | Status]", Assert.Single(differences.TablesOnlyInBase));
        Assert.Equal("old note", Assert.Single(differences.NotesOnlyInBase).Text);
        Assert.Equal("new note", Assert.Single(differences.NotesOnlyInTip).Text);
        Assert.False(differences.None);
    }

    [Fact]
    public void TwoRowsWithOneKeyCannotBeMatchedAndThrow()
    {
        BalanceReport report = Matrix("| vaelis | Tactical | 1 | enc_01 | Skirmish | 80% | BALANCED |", "| vaelis | Tactical | 1 | enc_01 | Skirmish | 81% | BALANCED |");

        Assert.Throws<GateException>(() => ReportComparer.Compare(report, report));
    }

    [Fact]
    public void ATableWithNoKeyColumnThrows()
    {
        BalanceReport report = BalanceReportParser.Parse("# Odd\n| Win% | Status |\n| --- | --- |\n| 50% | BALANCED |\n");

        Assert.Throws<GateException>(() => ReportComparer.Compare(report, report));
    }
}
