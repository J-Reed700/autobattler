namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>The middle value of a set of measurements.</summary>
internal static class Median
{
    /// <summary>
    /// The median of <paramref name="values"/>: the middle value of an odd count, the mean of the two middle values of an
    /// even count. A set with no values has no middle, so it throws; a caller that can meet one says "no data" itself.
    /// </summary>
    public static double Of(IEnumerable<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        List<double> sorted = values.Order().ToList();
        if (sorted.Count == 0)
        {
            throw new InvalidOperationException("A set with no values has no median.");
        }

        int mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) * 0.5;
    }
}
