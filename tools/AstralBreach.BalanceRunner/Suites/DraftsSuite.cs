using System.Diagnostics;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Suites;

/// <summary>The Monte Carlo draft campaign: each commander drafts a deck through the campaign's fights, once per seed.</summary>
internal sealed class DraftsSuite(
    IContentCatalog catalog,
    CommanderRoster roster,
    DraftRunSimulator simulator,
    TextWriter output)
{
    private readonly DraftTrialRunner _runs = new(simulator);

    public void Run(BalanceRunOptions options)
    {
        foreach (BattleModeKind mode in options.Modes)
        {
            var stopwatch = Stopwatch.StartNew();
            var conditions = new TrialConditions(mode, options.Depth, options.Trials);
            List<DraftCommanderAverages> commanders =
            [
                .. roster.Commanders.Select((commander, index) =>
                    new DraftCommanderAverages(
                        commander.Id.Value,
                        _runs.Run(new DraftEntrant(commander, index, DraftPools.CardsFor(catalog, commander)), conditions)))
            ];
            List<DraftSummaryRow> rows = DraftSummary.Rows(commanders);

            DraftSummaryPrinter.Print(output, ModeLabel.Of(mode), options.Trials, stopwatch.Elapsed, rows);
        }
    }
}
