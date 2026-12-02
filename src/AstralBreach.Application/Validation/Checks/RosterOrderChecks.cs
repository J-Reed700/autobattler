using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks the places commanders hold in the roster the title screen lists them by.</summary>
internal sealed class RosterOrderChecks
{
    private readonly ContentProblemLog _log;

    public RosterOrderChecks(ContentProblemLog log)
    {
        _log = log;
    }

    /// <summary>Each commander stands at a place of its own in the roster; a place shared is reported at each commander that holds it.</summary>
    public void Unshared(IEnumerable<CommanderDefinition> commanders)
    {
        IEnumerable<IGrouping<int, CommanderDefinition>> shared = commanders
            .OrderBy(commander => commander.Id.Value, StringComparer.Ordinal)
            .Where(commander => !_log.LoaderFoundMissingOrUnreadable(RosterOrderAt(commander)))
            .GroupBy(commander => commander.RosterOrder)
            .Where(place => place.Count() > 1);
        foreach (IGrouping<int, CommanderDefinition> place in shared)
        {
            foreach (CommanderDefinition commander in place)
            {
                _log.Report(ContentProblemKind.DuplicateRosterOrder, RosterOrderAt(commander), place.Key.ToString(CultureInfo.InvariantCulture));
            }
        }
    }

    private string RosterOrderAt(CommanderDefinition commander) =>
        $"{_log.Owner(nameof(IContentCatalog.Commanders), commander.Id.Value)}.RosterOrder";
}
