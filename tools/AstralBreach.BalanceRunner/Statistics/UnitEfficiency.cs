namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Scores how much a unit does for the energy its card costs, and flags the outliers of its class.</summary>
internal static class UnitEfficiency
{
    private const double ShieldHealWeight = 0.65;
    private const double StatusStackWeight = 4.0;
    private const double OutlierAboveMedianFactor = 1.35;
    private const double OutlierBelowMedianFactor = 0.65;

    /// <summary>
    /// <paramref name="amount"/> per point of energy spent. A card that costs nothing is counted as costing one, so
    /// the figure stays finite.
    /// </summary>
    public static double PerEnergy(double amount, int energyCost) => amount / Math.Max(1, energyCost);

    /// <summary>Damage plus weighted shielding, healing and status stacks per deploy, per point of energy spent.</summary>
    public static double Score(double avgDamage, double avgShieldHeal, double avgStatusStacks, int energyCost) =>
        PerEnergy(avgDamage + (ShieldHealWeight * avgShieldHeal) + (StatusStackWeight * avgStatusStacks), energyCost);

    /// <summary>
    /// The verdict on a unit scoring <paramref name="score"/> against the median of its class. A unit that never deployed,
    /// or whose class median is not above zero, has no basis for comparison.
    /// </summary>
    public static string Flag(double score, double? classMedian)
    {
        if (classMedian is not > 0.0)
        {
            return "NO DATA";
        }

        double median = classMedian.Value;
        if (score > median * OutlierAboveMedianFactor)
        {
            return "**OP**";
        }

        return score < median * OutlierBelowMedianFactor ? "**WEAK**" : "OK";
    }
}
