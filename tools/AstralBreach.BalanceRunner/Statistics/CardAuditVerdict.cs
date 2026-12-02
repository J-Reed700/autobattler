namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Scores a card by what the extra copies it is given change in a gauntlet, and flags the ones that are dead or overpowered.</summary>
internal static class CardAuditVerdict
{
    private const double WinDeltaWeight = 2.0;
    private const double HpDeltaWeight = 0.8;
    private const double PulsesDeltaWeight = 12.0;
    private const double DeadBelowPlayRatePercent = 15.0;
    private const double DeadAtOrBelowImpact = -10.0;
    private const double OpAtOrAboveImpact = 14.0;
    private const double OpAtOrAboveWinDelta = 8.0;

    /// <summary>More wins and remaining HP raise the score, and a longer fight lowers it.</summary>
    public static double ImpactScore(double winDelta, double hpPercentDelta, double pulsesDelta) =>
        (winDelta * WinDeltaWeight) + (hpPercentDelta * HpDeltaWeight) - (pulsesDelta * PulsesDeltaWeight);

    /// <summary>The verdict for a card that was played in <paramref name="playRatePercent"/> of the battles it was injected into.</summary>
    public static string Flag(double playRatePercent, double impactScore, double winDelta)
    {
        if (playRatePercent < DeadBelowPlayRatePercent || impactScore <= DeadAtOrBelowImpact)
        {
            return "**DEAD**";
        }

        return impactScore >= OpAtOrAboveImpact || winDelta >= OpAtOrAboveWinDelta ? "**OP**" : "OK";
    }
}
