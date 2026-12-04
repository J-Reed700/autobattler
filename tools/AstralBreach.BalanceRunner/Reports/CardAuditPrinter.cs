using System.Globalization;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints the card audit: the strongest and weakest cards overall, then every faction's cards.</summary>
internal static class CardAuditPrinter
{
    private const int StrongestShown = 15;
    private const int WeakestShown = 10;

    public static void Print(TextWriter output, string modeLabel, int trials, TimeSpan elapsed, IReadOnlyList<CardAuditRow> rows)
    {
        output.WriteLine();
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"# Card A/B Marginal Power Audit ({modeLabel}, {trials} paired seeds/encounter, {elapsed.TotalSeconds:F2}s)"));
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"DEAD: played in under {CardAuditVerdict.DeadBelowPlayRatePercent:0.##}% of battles, or no better than a card the bot never plays. " +
            $"OP: impact is a modified z-score outlier (Iglewicz-Hoaglin, {ImpactPeers.ModifiedZScoreCutoff:0.0##}) above the median of the played cards audited with the same commander. " +
            $"n/a: that commander has fewer than {ImpactPeers.MinimumPeers} played cards, or more than half of them share one impact (a MAD of 0), so there is nothing to judge OP against."));

        PrintSection(
            output,
            $"Top {StrongestShown} Strongest Cards",
            rows.OrderByDescending(r => r.Impact.ImpactScore).ThenBy(r => r.Card.CardId, StringComparer.Ordinal).Take(StrongestShown).ToList());

        PrintSection(
            output,
            $"Bottom {WeakestShown} Weakest / Dead Cards",
            rows.OrderBy(r => r.Impact.ImpactScore).ThenBy(r => r.Card.CardId, StringComparer.Ordinal).Take(WeakestShown).ToList());

        foreach (var factionGroup in rows.GroupBy(r => r.Card.Faction).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            PrintSection(
                output,
                $"Faction Breakdown — {factionGroup.Key}",
                factionGroup.OrderByDescending(r => r.Impact.ImpactScore).ThenBy(r => r.Card.CardId, StringComparer.Ordinal).ToList());
        }
    }

    private static void PrintSection(TextWriter output, string title, IReadOnlyList<CardAuditRow> rows)
    {
        output.WriteLine();
        output.WriteLine($"## {title}");
        output.WriteLine();
        output.WriteLine("| CardId | Faction | Type | Rarity | Cost | PlayRate% | Win% Δ | HP% Δ | Pulses Δ | ImpactScore | Flag |");
        output.WriteLine("| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

        foreach (CardAuditRow row in rows)
        {
            AuditedCard card = row.Card;
            CardImpactMeasure impact = row.Impact;
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {card.CardId} | {card.Faction} | {card.Type} | {card.Rarity} | {card.CostLabel} | {impact.PlayRatePercent:F1}% | {impact.WinDelta:+0.0;-0.0;0.0}% | {impact.HpPercentDelta:+0.0;-0.0;0.0}% | {impact.PulsesDelta:+0.00;-0.00;0.00} | {impact.ImpactScore:+0.0;-0.0;0.0} | {row.Flag} |"));
        }
    }
}
