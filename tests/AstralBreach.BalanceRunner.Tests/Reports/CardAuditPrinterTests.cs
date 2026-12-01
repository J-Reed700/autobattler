using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Reports;

public sealed class CardAuditPrinterTests
{
    [Fact]
    public void TheLegendNamesTheFewestPeersAndTheMadOfZeroThatLeaveACardWithoutAnOpJudgement()
    {
        var output = new StringWriter();

        CardAuditPrinter.Print(output, "Tactical", trials: 1, TimeSpan.Zero, rows: []);

        string legend = output.ToString().Split('\n').Single(line => line.StartsWith("DEAD:", StringComparison.Ordinal));
        Assert.Contains($"n/a: that commander has fewer than {ImpactPeers.MinimumPeers} played cards, or more than half of them share one impact (a MAD of 0)", legend);
        Assert.Contains("Iglewicz-Hoaglin", legend);
    }
}
