using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks that the IDs content names resolve to a definition, and that each definition sits under its own ID.</summary>
internal sealed class ReferenceChecks
{
    private readonly ContentProblemLog _log;

    public ReferenceChecks(ContentProblemLog log)
    {
        _log = log;
    }

    public void Reference<TId, TDefinition>(string location, TId id, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
    {
        if (!table.ContainsKey(id))
        {
            _log.Report(ContentProblemKind.DanglingReference, location, id.ToString() ?? string.Empty);
        }
    }

    public void OptionalReference<TId, TDefinition>(string location, TId? id, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
    {
        if (id.HasValue)
        {
            Reference(location, id.Value, table);
        }
    }

    public void RequiredReference<TId, TDefinition>(string location, TId? id, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
    {
        if (id.HasValue)
        {
            Reference(location, id.Value, table);
        }
        else
        {
            _log.Report(ContentProblemKind.MissingReference, location, string.Empty);
        }
    }

    public void KeysMatchIds<TId, TDefinition>(string section, IReadOnlyDictionary<TId, TDefinition> table, Func<TDefinition, TId> idOf)
        where TId : struct
    {
        foreach (KeyValuePair<TId, TDefinition> entry in table.OrderBy(e => e.Key.ToString(), StringComparer.Ordinal))
        {
            TId definitionId = idOf(entry.Value);
            if (!EqualityComparer<TId>.Default.Equals(entry.Key, definitionId))
            {
                _log.Report(ContentProblemKind.KeyMismatch, _log.Owner(section, entry.Key.ToString() ?? string.Empty), definitionId.ToString() ?? string.Empty);
            }
        }
    }
}
