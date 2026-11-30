using System.Diagnostics;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Suites;

/// <summary>The encounter matrix and commander parity: every roster commander against every encounter, in every mode.</summary>
internal sealed class EncountersSuite(
    IContentCatalog catalog,
    CommanderRoster roster,
    ProgressionProfileBuilder profiles,
    TextWriter output)
{
    private readonly EncounterTrialRunner _trials = new(catalog);

    public void Run(BalanceRunOptions options)
    {
        List<EncounterDefinition> encounters = SelectEncounters(options.ActFilter);

        var stopwatch = Stopwatch.StartNew();
        List<EncounterRow> rows = [.. roster.Commanders.SelectMany(commander => RowsFor(commander, encounters, options))];
        stopwatch.Stop();

        EncounterMatrixPrinter.Print(output, options, stopwatch.Elapsed, rows);
        CommanderActSummaryPrinter.Print(output, rows);
        CommanderParityPrinter.Print(output, rows);
    }

    private List<EncounterDefinition> SelectEncounters(int? actFilter) =>
        catalog.Encounters.Values
            .Where(e => !actFilter.HasValue || e.ActNumber == actFilter.Value)
            .OrderBy(e => e.ActNumber)
            .ThenBy(e => e.Tier)
            .ThenBy(e => e.Id.Value, StringComparer.Ordinal)
            .ToList();

    private List<EncounterRow> RowsFor(CommanderDefinition commander, List<EncounterDefinition> encounters, BalanceRunOptions options)
    {
        var profilesByAct = new Dictionary<int, ProgressionProfile>();
        List<EncounterRow> rows = [];

        foreach (BattleModeKind mode in options.Modes)
        {
            var conditions = new TrialConditions(mode, options.Depth, options.Trials);
            foreach (EncounterDefinition encounter in encounters)
            {
                if (!profilesByAct.TryGetValue(encounter.ActNumber, out ProgressionProfile? profile))
                {
                    profile = profiles.Build(commander, encounter.ActNumber);
                    profilesByAct[encounter.ActNumber] = profile;
                }

                rows.Add(RowFor(commander, profile, encounter, conditions));
            }
        }

        return rows;
    }

    private EncounterRow RowFor(
        CommanderDefinition commander,
        ProgressionProfile profile,
        EncounterDefinition encounter,
        TrialConditions conditions)
    {
        TrialAverages averages = _trials.Run(commander, profile, encounter, conditions).AveragesOver(conditions.Trials);
        var cell = new EncounterCell(commander.Id.Value, ModeLabel.Of(conditions.Mode), encounter.ActNumber, encounter.Id.Value, encounter.Tier);
        return new EncounterRow(cell, averages, EncounterStatus.Classify(averages.WinRatePercent));
    }
}
