namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>
/// The impacts of the cards audited with one commander that the bot plays: the peers a card is judged against. A card is
/// an outlier above them by the Iglewicz-Hoaglin modified z-score rule: its impact is further above the median than
/// <see cref="ModifiedZScoreCutoff"/> times <see cref="MadToSigma"/> times the median absolute deviation (MAD).
/// </summary>
internal sealed class ImpactPeers
{
    /// <summary>The fewest peers that make a median and a spread worth judging by.</summary>
    public const int MinimumPeers = 5;

    /// <summary>The modified z-score above which Iglewicz and Hoaglin call a value an outlier.</summary>
    private const double ModifiedZScoreCutoff = 3.5;

    /// <summary>The factor that makes the MAD of normally distributed values match their standard deviation.</summary>
    private const double MadToSigma = 1.4826;

    private ImpactPeers(int count, double median, double mad)
    {
        Count = count;
        Median = median;
        Mad = mad;
    }

    /// <summary>How many peers there are.</summary>
    public int Count { get; }

    /// <summary>The median impact; zero when there are too few peers to have one worth judging by.</summary>
    public double Median { get; }

    /// <summary>The median of the peers' distances from the median; zero when there are too few peers.</summary>
    public double Mad { get; }

    /// <summary>Whether there are enough peers, with enough spread between them, to call any card an outlier.</summary>
    public bool CanJudge => Count >= MinimumPeers && Mad > 0.0;

    /// <summary>The peers among <paramref name="impacts"/>.</summary>
    public static ImpactPeers Of(IEnumerable<double> impacts)
    {
        ArgumentNullException.ThrowIfNull(impacts);
        List<double> all = [.. impacts];
        if (all.Count < MinimumPeers)
        {
            return new ImpactPeers(all.Count, median: 0.0, mad: 0.0);
        }

        double median = Statistics.Median.Of(all);
        return new ImpactPeers(all.Count, median, Statistics.Median.Of(all.Select(v => Math.Abs(v - median))));
    }

    /// <summary>Whether <paramref name="impact"/> is far enough above the peers' to be an outlier; never when they cannot be judged by.</summary>
    public bool IsOutlierAbove(double impact) =>
        CanJudge && impact - Median > ModifiedZScoreCutoff * MadToSigma * Mad;
}
