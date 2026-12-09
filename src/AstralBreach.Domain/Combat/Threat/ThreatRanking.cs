namespace AstralBreach.Domain.Combat.Threat;

/// <summary>
/// Ranks positive-threat candidates by descending threat (treating differences within
/// <see cref="ThreatTuning.ThreatTieEpsilon"/> as tied) and ascending deterministic tie-break key.
/// </summary>
internal static class ThreatRanking
{
    public static (T Item, double Threat)? SelectTop<T, TTie>(
        IEnumerable<T> candidates,
        Func<T, double> threatOf,
        Func<T, TTie> tieBreaker)
        where TTie : IComparable<TTie>
    {
        bool hasBest = false;
        T best = default!;
        double bestThreat = double.NegativeInfinity;
        TTie bestTie = default!;

        foreach (T candidate in candidates)
        {
            double threat = threatOf(candidate);
            if (threat <= 0.0)
            {
                continue;
            }

            TTie tie = tieBreaker(candidate);
            if (!hasBest || IsBetter(threat, tie, bestThreat, bestTie))
            {
                hasBest = true;
                best = candidate;
                bestThreat = threat;
                bestTie = tie;
            }
        }

        return hasBest ? (best, bestThreat) : null;
    }

    private static bool IsBetter<TTie>(double threat, TTie tie, double bestThreat, TTie bestTie)
        where TTie : IComparable<TTie>
    {
        double delta = threat - bestThreat;
        if (delta > ThreatTuning.ThreatTieEpsilon)
        {
            return true;
        }

        return delta >= -ThreatTuning.ThreatTieEpsilon && tie.CompareTo(bestTie) < 0;
    }
}
