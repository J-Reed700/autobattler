using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class PeerParityTests
{
    [Fact]
    public void EachPeerIsJudgedAgainstTheMedianOfTheSet()
    {
        // Win medians: 51 (gaps -3, -1, 1, 19); HP medians: 50 (gaps 0, 0, 0, -16).
        PeerResult[] peers =
        [
            new(48.0, 50.0),
            new(50.0, 50.0),
            new(52.0, 50.0),
            new(70.0, 34.0)
        ];

        Assert.Equal(["PARITY OK", "PARITY OK", "PARITY OK", "[OP COMMANDER]"], PeerParity.Statuses(peers).ToArray());
    }

    [Fact]
    public void ALonePeerIsItsOwnMedian()
    {
        Assert.Equal(["PARITY OK"], PeerParity.Statuses([new PeerResult(5.0, 90.0)]).ToArray());
    }

    [Fact]
    public void AWeakPeerIsFlagged()
    {
        PeerResult[] peers = [new(60.0, 50.0), new(62.0, 50.0), new(40.0, 50.0)];

        Assert.Equal(["PARITY OK", "PARITY OK", "[WEAK COMMANDER]"], PeerParity.Statuses(peers).ToArray());
    }

    [Fact]
    public void NoPeersHaveNoMedian()
    {
        Assert.Throws<InvalidOperationException>(() => PeerParity.Statuses([]));
    }

    [Fact]
    public void TheDraftSummaryJudgesTheFullClearRateAndRemainingHp()
    {
        DraftCommanderAverages[] commanders =
        [
            new("a", Averages(fullClear: 10.0, hp: 30.0)),
            new("b", Averages(fullClear: 12.0, hp: 30.0)),
            new("c", Averages(fullClear: 40.0, hp: 30.0))
        ];

        List<DraftSummaryRow> rows = DraftSummary.Rows(commanders);

        Assert.Equal(["a", "b", "c"], rows.Select(r => r.CommanderId));
        Assert.Equal(["PARITY OK", "PARITY OK", "[OP COMMANDER]"], rows.Select(r => r.ParityStatus));
        Assert.Equal(40.0, rows[2].Averages.FullClearPercent);
    }

    private static DraftAverages Averages(double fullClear, double hp) =>
        new(Act1ClearPercent: 0.0, Act2ClearPercent: 0.0, FullClearPercent: fullClear, AvgFightsCleared: 0.0, AvgHpRemainingPercent: hp, AvgUnattributedDotPerFight: 0.0);
}
