using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Flags each measured card against the other cards audited with its own commander that the bot plays.</summary>
internal static class PeerFlagging
{
    public static List<CardAuditRow> Flag(IReadOnlyList<MeasuredCard> measured)
    {
        ArgumentNullException.ThrowIfNull(measured);
        Dictionary<CommanderDefId, ImpactPeers> peersOf = measured
            .GroupBy(m => m.Commander)
            .ToDictionary(
                g => g.Key,
                g => ImpactPeers.Of(g.Where(m => CardAuditVerdict.IsPlayed(m.Impact.PlayRatePercent)).Select(m => m.Impact.ImpactScore)));

        return
        [
            .. measured.Select(m => new CardAuditRow(
                m.Card,
                m.Impact,
                CardAuditVerdict.Flag(m.Impact.PlayRatePercent, m.Impact.ImpactScore, peersOf[m.Commander])))
        ];
    }
}
