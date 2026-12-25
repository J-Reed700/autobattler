using System.Collections.Frozen;
using System.Collections.Immutable;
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

/// <summary>Unit combat telemetry and the outlier detector: every unit card played by the commanders of its faction through the gauntlet.</summary>
internal sealed class UnitsSuite(
    IContentCatalog catalog,
    CommanderRoster roster,
    ProgressionProfileBuilder profiles,
    TextWriter output)
{
    private readonly UnitAuditRunner _audit = new(catalog, profiles);

    public void Run(BalanceRunOptions options)
    {
        ImmutableArray<EncounterDefinition> gauntlet = GauntletEncounters.Resolve(catalog);
        List<CardDefinition> unitCards = SelectUnitCards();
        Dictionary<UnitDefId, UnitIdentity> units = UnitCardIdentification.Identify(catalog, unitCards);
        FrozenDictionary<CommanderDefId, ImmutableArray<CardDefId>> draftPools =
            roster.Commanders.ToFrozenDictionary(c => c.Id, c => DraftPools.CardsFor(catalog, c));
        List<UnitAuditEntry> entries =
        [
            .. unitCards.SelectMany(card => roster.ForCardFaction(card.FactionTag)
                .Select(commander => new UnitAuditEntry(card, commander, draftPools[commander.Id])))
        ];

        foreach (BattleModeKind mode in options.Modes)
        {
            var stopwatch = Stopwatch.StartNew();
            var conditions = new TrialConditions(mode, options.Depth, options.Trials);
            UnitTelemetryLedger ledger = _audit.Run(entries, gauntlet, conditions);

            UnitReport report = UnitOutliers.Judge(UnitTelemetryRows.Build(units, ledger));
            UnitTelemetryPrinter.Print(output, ModeLabel.Of(mode), options.Trials, stopwatch.Elapsed, report);
        }
    }

    private List<CardDefinition> SelectUnitCards() =>
        catalog.Cards.Values
            .Where(c => c.Play.CardType is CardType.Unit or CardType.Banner)
            .OrderBy(c => c.FactionTag.ToString(), StringComparer.Ordinal)
            .ThenBy(c => c.Id.Value, StringComparer.Ordinal)
            .ToList();
}
