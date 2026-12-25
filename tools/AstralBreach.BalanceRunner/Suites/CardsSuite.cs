using System.Diagnostics;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.BalanceRunner.Suites;

/// <summary>The card audit: how much extra copies of each card change a commander's results in the gauntlet.</summary>
internal sealed class CardsSuite(
    IContentCatalog catalog,
    CommanderRoster roster,
    ProgressionProfileBuilder profiles,
    TextWriter output)
{
    public void Run(BalanceRunOptions options)
    {
        var gauntlet = new GauntletRunner(catalog, profiles, GauntletEncounters.Resolve(catalog));
        List<CardDefinition> auditCards = catalog.Cards.Values
            .Where(OfferableCards.IsOffered)
            .OrderBy(c => c.FactionTag.ToString(), StringComparer.Ordinal)
            .ThenBy(c => c.Id.Value, StringComparer.Ordinal)
            .ToList();

        foreach (BattleModeKind mode in options.Modes)
        {
            var stopwatch = Stopwatch.StartNew();
            var conditions = new TrialConditions(mode, options.Depth, options.Trials);
            Dictionary<CommanderDefId, GauntletMetrics> baselines =
                roster.Commanders.ToDictionary(c => c.Id, c => gauntlet.RunBaseline(c, conditions));

            List<MeasuredCard> measured = [];
            foreach (CardDefinition card in auditCards)
            {
                CommanderDefinition commander = roster.AuditCommanderFor(card.FactionTag);
                GauntletMetrics variant = gauntlet.RunWithCard(commander, conditions, card.Id);
                measured.Add(Measure(card, commander.Id, baselines[commander.Id], variant));
            }

            List<CardAuditRow> rows = PeerFlagging.Flag(measured);
            CardAuditPrinter.Print(output, ModeLabel.Of(mode), options.Trials, stopwatch.Elapsed, rows);
        }
    }

    private static MeasuredCard Measure(CardDefinition card, CommanderDefId commander, GauntletMetrics baseline, GauntletMetrics variant)
    {
        double winDelta = variant.WinRatePercent - baseline.WinRatePercent;
        double hpPercentDelta = variant.AvgHpLeftPercent - baseline.AvgHpLeftPercent;
        double pulsesDelta = variant.AvgPulses - baseline.AvgPulses;
        double impactScore = CardAuditVerdict.ImpactScore(winDelta, hpPercentDelta, pulsesDelta);
        double playRate = variant.InjectedCardPlayRatePercent;

        string costLabel = card.Cost.IsXCost
            ? "X"
            : card.Cost.Energy.ToString(CultureInfo.InvariantCulture);

        return new MeasuredCard(
            commander,
            new AuditedCard(card.Id.Value, card.FactionTag.ToString().ToLowerInvariant(), card.Play.CardType, card.Rarity, costLabel),
            new CardImpactMeasure(playRate, winDelta, hpPercentDelta, pulsesDelta, impactScore));
    }
}
