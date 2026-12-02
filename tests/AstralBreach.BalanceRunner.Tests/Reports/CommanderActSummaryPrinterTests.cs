using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Reports;

public sealed class CommanderActSummaryPrinterTests
{
    [Fact]
    public void TheTablePutsEachCommandersActsInTheirColumnsAndTheOverallLast()
    {
        EncounterRow[] rows =
        [
            Row("vaelis", act: 1, win: 40.0),
            Row("vaelis", act: 1, win: 60.0),
            Row("vaelis", act: 2, win: 20.0),
            Row("kaelen", act: 2, win: 80.0)
        ];
        using var output = new StringWriter { NewLine = "\n" };

        CommanderActSummaryPrinter.Print(output, rows);

        Assert.Equal(
            "\n" +
            "## Commander × Act Summary (Avg Win%)\n" +
            "\n" +
            "| Commander | Mode | Act 1 | Act 2 | Overall |\n" +
            "| --- | --- | ---: | ---: | ---: |\n" +
            "| vaelis | Tactical | 50.0% | 20.0% | 40.0% |\n" +
            "| kaelen | Tactical | N/A | 80.0% | 80.0% |\n",
            output.ToString());
    }

    [Fact]
    public void NoRowsPrintNothing()
    {
        using var output = new StringWriter();

        CommanderActSummaryPrinter.Print(output, []);

        Assert.Equal(string.Empty, output.ToString());
    }

    private static EncounterRow Row(string commander, int act, double win) =>
        new(
            new EncounterCell(commander, "Tactical", act, EncounterId: "enc", EncounterTier.Skirmish),
            new TrialAverages(WinRatePercent: win, AvgHpLeft: 0.0, AvgHpLeftPercent: 0.0, AvgPulses: 0.0, AvgUnattributedDot: 0.0),
            Status: "BALANCED");
}
