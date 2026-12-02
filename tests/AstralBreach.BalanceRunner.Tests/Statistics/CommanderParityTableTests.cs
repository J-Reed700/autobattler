using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class CommanderParityTableTests
{
    [Fact]
    public void ACommandersRowsAreAveragedAndJudgedAgainstTheMedianOfItsMode()
    {
        EncounterRow[] rows =
        [
            Row("a", "Tactical", win: 40.0, hpLeft: 50.0),
            Row("a", "Tactical", win: 60.0, hpLeft: 50.0),
            Row("b", "Tactical", win: 52.0, hpLeft: 50.0),
            Row("c", "Tactical", win: 90.0, hpLeft: 50.0),
            Row("a", "Blitz", win: 10.0, hpLeft: 20.0)
        ];

        var table = CommanderParityTable.Build(rows);

        Assert.Equal(["a", "b", "c", "a"], table.Select(r => r.CommanderId));
        Assert.Equal(["Tactical", "Tactical", "Tactical", "Blitz"], table.Select(r => r.ModeLabel));
        Assert.Equal([50.0, 52.0, 90.0, 10.0], table.Select(r => r.WinPercent));
        Assert.Equal(["PARITY OK", "PARITY OK", "[OP COMMANDER]", "PARITY OK"], table.Select(r => r.Status));
    }

    [Fact]
    public void NoRowsMakeNoTable()
    {
        Assert.Empty(CommanderParityTable.Build([]));
    }

    private static EncounterRow Row(string commander, string mode, double win, double hpLeft) =>
        new(
            new EncounterCell(commander, mode, ActNumber: 1, EncounterId: "enc", EncounterTier.Skirmish),
            new TrialAverages(WinRatePercent: win, AvgHpLeft: 0.0, AvgHpLeftPercent: hpLeft, AvgPulses: 3.0, AvgUnattributedDot: 1.0),
            Status: "BALANCED");
}
