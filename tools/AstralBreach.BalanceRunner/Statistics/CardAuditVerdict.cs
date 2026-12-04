namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>
/// Scores a card by what the extra copies it is given change in a gauntlet against the same number of copies of a card the
/// bot never plays, and flags the ones that are dead, or overpowered against the cards they are audited with.
/// </summary>
internal static class CardAuditVerdict
{
    /// <summary>The flag of a card that is not dead and has no peers to be judged OP or OK against.</summary>
    public const string NotJudged = "n/a";

    /// <summary>Minimum play-rate percentage required for a card to avoid being judged dead.</summary>
    public const double DeadBelowPlayRatePercent = 15.0;

    private const double WinDeltaWeight = 2.0;
    private const double HpDeltaWeight = 0.8;
    private const double PulsesDeltaWeight = 12.0;

    /// <summary>The impact of a card that does no more than a card the bot never plays.</summary>
    private const double DeadAtOrBelowImpact = 0.0;

    /// <summary>More wins and remaining HP raise the score, and a longer fight lowers it.</summary>
    public static double ImpactScore(double winDelta, double hpPercentDelta, double pulsesDelta) =>
        (winDelta * WinDeltaWeight) + (hpPercentDelta * HpDeltaWeight) - (pulsesDelta * PulsesDeltaWeight);

    /// <summary>
    /// The verdict for a card played in <paramref name="playRatePercent"/> of the battles it was injected into: dead when it is
    /// hardly played or does no more than the dud, else overpowered when it is an outlier above <paramref name="peers"/>.
    /// A card that is not dead, among peers too few or too alike to judge it by, is <see cref="NotJudged"/>, not OK.
    /// </summary>
    public static string Flag(double playRatePercent, double impactScore, ImpactPeers peers)
    {
        ArgumentNullException.ThrowIfNull(peers);
        if (IsDead(playRatePercent, impactScore))
        {
            return "**DEAD**";
        }

        if (!peers.CanJudge)
        {
            return NotJudged;
        }

        return peers.IsOutlierAbove(impactScore) ? "**OP**" : "OK";
    }

    /// <summary>Whether the bot plays a card in enough battles for its impact to be compared with the cards it is audited with.</summary>
    public static bool IsPlayed(double playRatePercent) => playRatePercent >= DeadBelowPlayRatePercent;

    private static bool IsDead(double playRatePercent, double impactScore) =>
        !IsPlayed(playRatePercent) || impactScore <= DeadAtOrBelowImpact;
}
