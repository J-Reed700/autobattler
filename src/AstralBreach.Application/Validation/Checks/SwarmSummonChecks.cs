using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks the unit a side's Swarm synergy summons.</summary>
internal sealed class SwarmSummonChecks
{
    private readonly ContentProblemLog _log;
    private readonly IContentCatalog _catalog;

    public SwarmSummonChecks(ContentProblemLog log, IContentCatalog catalog)
    {
        _log = log;
        _catalog = catalog;
    }

    /// <summary>
    /// <paramref name="side"/>'s Swarm synergy leaves its summon where one of the side's units falls, so exactly one unit
    /// must be stated to be the side's summon: the units lack one at their section, and a second is reported at the entry
    /// that states it.
    /// </summary>
    public void ExactlyOneFor(Faction side)
    {
        List<UnitDefinition> summons = [.. _catalog.Units.Values
            .Where(unit => unit.Profile.SwarmSummonFor == side)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)];
        if (summons.Count == 0)
        {
            _log.Report(ContentProblemKind.MissingSwarmSummon, _log.Section(nameof(_catalog.Units)), side.ToString());
        }

        foreach (UnitDefinition extra in summons.Skip(1))
        {
            _log.Report(ContentProblemKind.DuplicateSwarmSummon, _log.Owner(nameof(_catalog.Units), extra.Id.Value), side.ToString());
        }
    }
}
