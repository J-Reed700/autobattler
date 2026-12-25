using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

public sealed class WinRateSnapshotTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 2, 50)]
    [InlineData(2, 3, 67)]
    public void RecordsCommanderAndModeStandingsShareRoundedWinRatePercent(int victories, int runs, int expectedPercent)
    {
        var records = new RunRecordsSnapshot(runs, victories, null, new Dictionary<CommanderDefId, int>(), null, null, new WinStreakSnapshot(0, 0));
        var commander = new CommanderStandingSnapshot(new CommanderDefId("vaelis"), "Vaelis", runs, victories, new CommanderDepthRecordSnapshot(null, []), new CommanderScoreBestSnapshot(null, null), new CommanderCombatTotalsSnapshot(0, 0));
        var mode = new ModeStandingSnapshot(BattleModeKind.TacticalClash, runs, victories, null, null);

        Assert.Equal(expectedPercent, records.WinRatePercent);
        Assert.Equal(expectedPercent, commander.WinRatePercent);
        Assert.Equal(expectedPercent, mode.WinRatePercent);
    }
}
