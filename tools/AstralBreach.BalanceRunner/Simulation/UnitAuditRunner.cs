using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Fights the audited unit cards through the gauntlet and sums the telemetry of every unit that fought.</summary>
internal sealed class UnitAuditRunner(IContentCatalog catalog, ProgressionProfileBuilder profiles)
{
    private readonly UnitTrialRunner _trials = new(catalog);

    /// <summary>The telemetry of every entry's trials against every encounter of <paramref name="gauntlet"/>, summed in that order.</summary>
    public UnitTelemetryLedger Run(IEnumerable<UnitAuditEntry> entries, ImmutableArray<EncounterDefinition> gauntlet, TrialConditions conditions)
    {
        ArgumentNullException.ThrowIfNull(entries);

        return UnitTelemetryLedger.Sum(
            entries.SelectMany(entry => gauntlet.Select(encounter =>
                _trials.Run(entry, profiles.Build(entry.Commander, encounter.ActNumber), encounter, conditions))));
    }
}
