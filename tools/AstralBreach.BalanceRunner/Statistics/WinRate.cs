namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>The one way the report averages the win rates of encounter rows.</summary>
internal static class WinRate
{
    /// <summary>The mean of the rows' win rates, each row weighing the same however many trials it took.</summary>
    /// <exception cref="InvalidOperationException">There are no rows.</exception>
    public static double MeanPercent(IEnumerable<EncounterRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return rows.Average(r => r.Averages.WinRatePercent);
    }
}
