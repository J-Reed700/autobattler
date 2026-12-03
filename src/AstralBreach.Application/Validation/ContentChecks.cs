using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Validation;

/// <summary>
/// The individual checks <see cref="ContentValidator"/> applies, collecting problems instead of stopping
/// at the first one.
/// </summary>
internal sealed class ContentChecks
{
    private readonly IContentCatalog _catalog;
    private readonly IReadOnlyDictionary<string, string> _sources;
    private readonly IReadOnlySet<Type> _supportedEffectKinds;
    private readonly IReadOnlySet<string> _knownEventKinds;
    private readonly List<ContentProblem> _loadProblems = [];
    private readonly List<ContentProblem> _problems = [];

    public ContentChecks(
        IContentCatalog catalog,
        IReadOnlyDictionary<string, string> sources,
        IReadOnlySet<Type> supportedEffectKinds,
        IReadOnlySet<string> knownEventKinds)
    {
        _catalog = catalog;
        _sources = sources;
        _supportedEffectKinds = supportedEffectKinds;
        _knownEventKinds = knownEventKinds;
    }

    /// <summary>
    /// The load problems, then every problem the checks found, so a problem at or under the place of a load
    /// problem is never hidden. One defect is still one problem: no check reports at or under a field the loader
    /// found missing or unreadable, since the check would only see that defect again, through the stand-in or the
    /// absence the loader left in its place.
    /// </summary>
    // Not a collection expression: spreading a List compiles to CollectionsMarshal, and Application may not
    // reference System.Runtime.InteropServices (PureLayerAssemblyTests).
    public ContentValidationReport ToReport() => new(_loadProblems.Concat(_problems).ToList());

    /// <summary>The location of <paramref name="section"/>, naming the file it came from.</summary>
    /// <exception cref="KeyNotFoundException">The loaded content does not say where the section came from.</exception>
    public string Section(string section) => ContentLocation.Of(_sources[section], section);

    /// <summary>The location of definition <paramref name="id"/> in <paramref name="section"/>, naming the file it came from.</summary>
    /// <exception cref="KeyNotFoundException">The loaded content does not say where the section came from.</exception>
    public string Owner(string section, string id) => ContentLocation.Of(_sources[section], section, id);

    public void Loaded(IReadOnlyList<ContentProblem> loadProblems) => _loadProblems.AddRange(loadProblems);

    /// <summary>Checks every part of the steps, naming each problem by the path of the part and the field at fault.</summary>
    public void Effects(string location, IReadOnlyList<EffectStep> steps)
    {
        foreach ((string at, EffectPart part) in steps.SelectMany((step, i) => step.FlattenAt($"{location}[{i}]")))
        {
            if (!_supportedEffectKinds.Contains(part.GetType()))
            {
                Report(ContentProblemKind.UnsupportedEffectKind, at, part.GetType().Name);
            }

            foreach ((string field, UnitDefId unit) in part.UnitsNamed)
            {
                Reference($"{at}.{field}", unit, _catalog.Units);
            }
        }
    }

    /// <summary>A unit's active ability must not refill a whole mana pool for free, which recasts without end; each such action is reported.</summary>
    public void NoManaLoop(string location, UnitDefinition unit)
    {
        foreach ((string at, string kind) in UnitManaLoops.In(unit, location))
        {
            Report(ContentProblemKind.UnitManaLoop, at, kind);
        }
    }

    /// <summary>
    /// An order card is played for its order effects and no other card type runs them, so an order card must
    /// have them and any other card must not.
    /// </summary>
    public void OrderEffects(string location, CardDefinition card)
    {
        bool isOrder = card.Play.CardType == CardType.Order;
        if (isOrder && card.Play.OrderEffects is null)
        {
            Report(ContentProblemKind.MissingEffectField, location, string.Empty);
        }
        else if (!isOrder && card.Play.OrderEffects is not null)
        {
            Report(ContentProblemKind.OrderEffectsOnNonOrderCard, location, card.Play.CardType.ToString());
        }

        Effects(location, card.Play.OrderEffects ?? []);
    }

    public void EventKind(string location, TriggerDefinition trigger)
    {
        string at = $"{location}.EventKind";
        if (string.IsNullOrWhiteSpace(trigger.Reaction.EventKind))
        {
            // Stat-only equipment augments legitimately have no event kind; effects without one never fire. A list
            // with a step the loader could not read loads no steps, so a problem in a step says the file has some.
            if (trigger.Reaction.Effects.Count > 0 || LoaderReportedInStepOf($"{location}.Effects"))
            {
                Report(ContentProblemKind.MissingEventKind, at, string.Empty);
            }

            return;
        }

        if (!_knownEventKinds.Contains(trigger.Reaction.EventKind))
        {
            Report(ContentProblemKind.UnknownEventKind, at, trigger.Reaction.EventKind);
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

    /// <summary>
    /// A doctrine carries at least one trigger, and only doctrine triggers. One whose triggers the loader left out,
    /// as each named nothing, has that defect reported there and not again here.
    /// </summary>
    public void DoctrineTriggers(string location, IReadOnlyList<TriggerDefinition> triggers)
    {
        if (!LoaderReportedInStepOf(location))
        {
            AtLeast(location, triggers.Count, minimum: 1);
        }

        foreach (TriggerDefinition trigger in triggers.Where(trigger => trigger.Reaction.Priority != TriggerPriority.Doctrine))
        {
            Report(ContentProblemKind.NotADoctrineTrigger, location, trigger.Id.Value);
        }
    }

    /// <summary>What the player can be given never names a doctrine trigger: only an encounter's bearer carries one.</summary>
    public void NotOffered(string location, TriggerDefinition? trigger)
    {
        if (trigger?.Reaction.Priority == TriggerPriority.Doctrine)
        {
            Report(ContentProblemKind.DoctrineTriggerOffered, location, trigger.Id.Value);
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
                Report(ContentProblemKind.BearerWithoutDoctrine, at, string.Empty);
            }
            else if (bearer is int first)
            {
                Report(ContentProblemKind.DuplicateDoctrineBearer, at, $"Spawns[{first.ToString(CultureInfo.InvariantCulture)}]");
            }
            else
            {
                bearer = i;
            }
        }

        if (encounter.DoctrineId is DoctrineDefId doctrine && bearer is null)
        {
            Report(ContentProblemKind.MissingDoctrineBearer, $"{location}.Spawns", doctrine.Value);
        }
    }

    public void AtLeast(string location, int count, int minimum)
    {
        if (count < minimum)
        {
            Report(ContentProblem.TooFewEntries(location, count, minimum));
        }
    }

    /// <summary>An enemy spawns on a hex of the board every battle is fought on.</summary>
    public void OnBoard(string location, EnemySpawnSpec spawn)
    {
        bool onBoard = spawn.Col is >= 0 and < BattlefieldGrid.DefaultColumns
            && spawn.Row is >= 0 and < BattlefieldGrid.DefaultRows;
        if (!onBoard)
        {
            Report(ContentProblemKind.SpawnOffBoard, location, string.Create(CultureInfo.InvariantCulture, $"{spawn.Col}, {spawn.Row}"));
        }
    }

    /// <summary>A number lies in the range the rules that use it allow; one outside it is reported as stated.</summary>
    public void InRange(string location, bool inRange, IFormattable value)
    {
        if (!inRange)
        {
            Report(ContentProblemKind.ValueOutOfRange, location, value.ToString(null, CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    /// <paramref name="side"/>'s Swarm synergy leaves its summon where one of the side's units falls, so exactly one unit
    /// must be stated to be the side's summon: the units lack one at their section, and a second is reported at the entry
    /// that states it.
    /// </summary>
    public void SwarmSummon(Faction side)
    {
        List<UnitDefinition> summons = [.. _catalog.Units.Values
            .Where(unit => unit.Profile.SwarmSummonFor == side)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)];
        if (summons.Count == 0)
        {
            Report(ContentProblemKind.MissingSwarmSummon, Section(nameof(_catalog.Units)), side.ToString());
        }

        foreach (UnitDefinition extra in summons.Skip(1))
        {
            Report(ContentProblemKind.DuplicateSwarmSummon, Owner(nameof(_catalog.Units), extra.Id.Value), side.ToString());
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
                Report(ContentProblemKind.KeyMismatch, Owner(section, entry.Key.ToString() ?? string.Empty), definitionId.ToString() ?? string.Empty);
            }
        }
    }

    private void Report(ContentProblemKind kind, string location, string value) =>
        Report(new ContentProblem(kind, location, value));

    private void Report(ContentProblem problem)
    {
        if (!LoaderFoundMissingOrUnreadable(problem.Location))
        {
            _problems.Add(problem);
        }
    }

    // Only these say the field itself is absent, blank or unreadable. An unknown key reported at the same location
    // is another key whose name differs only in case, so it says nothing about this one. A field under one the
    // loader found missing, such as a stat of a unit whose stats are left out, is the stand-in's.
    private bool LoaderFoundMissingOrUnreadable(string location) =>
        _loadProblems.Any(loaded => IsAtOrUnder(location, loaded.Location)
            && loaded.Kind is ContentProblemKind.MissingEffectField or ContentProblemKind.WrongEffectFieldType
                or ContentProblemKind.MissingField or ContentProblemKind.MissingReference);

    private static bool IsAtOrUnder(string location, string field) =>
        location == field
        || location.StartsWith($"{field}.", StringComparison.Ordinal)
        || location.StartsWith($"{field}[", StringComparison.Ordinal);

    private bool LoaderReportedInStepOf(string listLocation) =>
        _loadProblems.Any(loaded => loaded.Location.StartsWith($"{listLocation}[", StringComparison.Ordinal));
}
