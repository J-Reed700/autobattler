namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Judges each commander's drafted runs against the median commander.</summary>
internal static class DraftSummary
{
    /// <summary>A row per commander, in order; the full-clear rate and the HP at the end stand for the win rate and remaining HP.</summary>
    public static List<DraftSummaryRow> Rows(IReadOnlyList<DraftCommanderAverages> commanders)
    {
        ArgumentNullException.ThrowIfNull(commanders);
        List<PeerResult> peers = [.. commanders.Select(c => new PeerResult(c.Averages.FullClearPercent, c.Averages.AvgHpRemainingPercent))];
        var statuses = PeerParity.Statuses(peers);

        return [.. commanders.Select((c, i) => new DraftSummaryRow(c.CommanderId, c.Averages, statuses[i]))];
    }
}
