using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Validation;

/// <summary>
/// The individual checks <see cref="ContentValidator"/> applies, collecting problems instead of stopping
/// at the first one.
/// </summary>
internal sealed class ContentChecks
{
    private readonly IContentCatalog _catalog;
    private readonly IReadOnlySet<string> _registeredEffectKeys;
    private readonly IReadOnlySet<string> _knownEventKinds;
    private readonly List<ContentProblem> _problems = [];

    public ContentChecks(IContentCatalog catalog, IReadOnlySet<string> registeredEffectKeys, IReadOnlySet<string> knownEventKinds)
    {
        _catalog = catalog;
        _registeredEffectKeys = registeredEffectKeys;
        _knownEventKinds = knownEventKinds;
    }

    public ContentValidationReport ToReport() => new([.. _problems]);

    public void Effects(string location, IReadOnlyList<EffectSpec> effects)
    {
        for (int i = 0; i < effects.Count; i++)
        {
            EffectSpec effect = effects[i];
            string at = $"{location}[{i}]";
            if (!_registeredEffectKeys.Contains(effect.EffectKey))
            {
                Report(ContentProblemKind.UnknownEffectKey, $"{at}.EffectKey", effect.EffectKey);
            }

            OptionalReference($"{at}.SummonUnitDefId", effect.SummonUnitDefId, _catalog.Units);
            OptionalReference($"{at}.AugmentDefId", effect.AugmentDefId, _catalog.Augments);
        }
    }

    public void EventKind(string location, TriggerDefinition trigger)
    {
        string at = $"{location}.EventKind";
        if (string.IsNullOrWhiteSpace(trigger.EventKind))
        {
            // Stat-only equipment augments legitimately have no event kind; effects without one never fire.
            if (trigger.Effects.Count > 0)
            {
                Report(ContentProblemKind.MissingEventKind, at, string.Empty);
            }

            return;
        }

        if (!_knownEventKinds.Contains(trigger.EventKind))
        {
            Report(ContentProblemKind.UnknownEventKind, at, trigger.EventKind);
        }
    }

    public void Reference<TId, TDefinition>(string location, TId id, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
    {
        if (!table.ContainsKey(id))
        {
            Report(ContentProblemKind.DanglingReference, location, id.ToString() ?? string.Empty);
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
            Report(ContentProblemKind.MissingReference, location, string.Empty);
        }
    }

    public void Required(string location, bool isPresent)
    {
        if (!isPresent)
        {
            Report(ContentProblemKind.MissingReference, location, string.Empty);
        }
    }

    public void AtLeast(string location, int count, int minimum)
    {
        if (count < minimum)
        {
            Report(ContentProblemKind.TooFewEntries, location,
                string.Create(CultureInfo.InvariantCulture, $"{count}, under the minimum of {minimum}"));
        }
    }

    public void NotNegativeCost(string location, int cost)
    {
        if (cost < 0)
        {
            Report(ContentProblemKind.NegativeCost, location, cost.ToString(CultureInfo.InvariantCulture));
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
                Report(ContentProblemKind.KeyMismatch, $"{section}[{entry.Key}]", definitionId.ToString() ?? string.Empty);
            }
        }
    }

    private void Report(ContentProblemKind kind, string location, string value) =>
        _problems.Add(new ContentProblem(kind, location, value));
}
