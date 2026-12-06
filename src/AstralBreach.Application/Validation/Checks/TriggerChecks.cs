using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks the triggers content carries, and the doctrines and bearers that bring them into battle.</summary>
internal sealed class TriggerChecks
{
    private readonly ContentProblemLog _log;
    private readonly IContentCatalog _catalog;
    private readonly EffectChecks _effects;
    private readonly ValueChecks _values;

    public TriggerChecks(ContentProblemLog log, IContentCatalog catalog, EffectChecks effects, ValueChecks values)
    {
        _log = log;
        _catalog = catalog;
        _effects = effects;
        _values = values;
    }

    /// <summary>
    /// A trigger's reaction is checked: its effects, and that it is scoped to a unit or a side only if its event is
    /// about a unit. Equipment that only grants stats has none.
    /// </summary>
    public void Reaction(string location, TriggerDefinition trigger)
    {
        if (trigger.Reaction is not { } reaction)
        {
            return;
        }

        _effects.Effects($"{location}.Effects", reaction.Effects);
        _values.InRange($"{location}.AfterActivations", reaction.AfterActivations >= 1, reaction.AfterActivations);
        if (reaction.Scope != TriggerScope.Any && !DomainEventKinds.HasActor(reaction.Event))
        {
            _log.Report(ContentProblemKind.ScopeWithoutActor, $"{location}.Scope", reaction.Scope.ToString());
        }
    }

    /// <summary>
    /// What is put into play on a battle's side, a relic's or a unit's innate trigger, answers an event; one that only
    /// grants stats could never be. A trigger whose event the loader rejected has that defect reported there.
    /// </summary>
    public void Answers(string location, TriggerDefinition? trigger)
    {
        if (trigger is { Reaction: null } && !_log.LoaderReportedAt($"{_log.Owner(nameof(IContentCatalog.Augments), trigger.Id.Value)}.EventKind"))
        {
            _log.Report(ContentProblemKind.MissingEventKind, location, trigger.Id.Value);
        }
    }

    /// <summary>What the player can be given never names a doctrine trigger: only an encounter's bearer carries one.</summary>
    public void NotOffered(string location, TriggerDefinition? trigger)
    {
        if (trigger?.Reaction?.Priority == TriggerPriority.Doctrine)
        {
            _log.Report(ContentProblemKind.DoctrineTriggerOffered, location, trigger.Id.Value);
        }
    }

    /// <summary>As <see cref="NotOffered(string, TriggerDefinition?)"/>, for a trigger named by ID; one naming nothing is reported elsewhere.</summary>
    public void NotOffered(string location, AugmentDefId? id)
    {
        if (id is AugmentDefId named && _catalog.Augments.TryGetValue(named, out TriggerDefinition? trigger))
        {
            NotOffered(location, trigger);
        }
    }

    /// <summary>
    /// A doctrine carries at least one trigger, and only doctrine triggers. One whose triggers the loader left out,
    /// as each named nothing, has that defect reported there and not again here.
    /// </summary>
    public void DoctrineTriggers(string location, IReadOnlyList<TriggerDefinition> triggers)
    {
        if (!_log.LoaderReportedInStepOf(location))
        {
            _values.AtLeast(location, triggers.Count, minimum: 1);
        }

        foreach (TriggerDefinition trigger in triggers.Where(trigger => trigger.Reaction?.Priority != TriggerPriority.Doctrine))
        {
            _log.Report(ContentProblemKind.NotADoctrineTrigger, location, trigger.Id.Value);
        }
    }

    /// <summary>
    /// An encounter that names a doctrine marks exactly one spawn its bearer, and one that names none marks none.
    /// Each surplus or unwanted mark is reported at its spawn.
    /// </summary>
    public void DoctrineBearers(string location, EncounterDefinition encounter)
    {
        int? bearer = null;
        for (int i = 0; i < encounter.Spawns.Count; i++)
        {
            string at = $"{location}.Spawns[{i}].IsDoctrineBearer";
            if (!encounter.Spawns[i].IsDoctrineBearer)
            {
                continue;
            }

            if (encounter.DoctrineId is null)
            {
                _log.Report(ContentProblemKind.BearerWithoutDoctrine, at, string.Empty);
            }
            else if (bearer is int first)
            {
                _log.Report(ContentProblemKind.DuplicateDoctrineBearer, at, $"Spawns[{first.ToString(CultureInfo.InvariantCulture)}]");
            }
            else
            {
                bearer = i;
            }
        }

        if (encounter.DoctrineId is DoctrineDefId doctrine && bearer is null)
        {
            _log.Report(ContentProblemKind.MissingDoctrineBearer, $"{location}.Spawns", doctrine.Value);
        }
    }
}
